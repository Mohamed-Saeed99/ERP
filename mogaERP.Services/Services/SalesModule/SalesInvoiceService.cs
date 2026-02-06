using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.InventoryModule.MaterialIssues;
using mogaERP.Domain.Contracts.SalesModule.Customer;
using mogaERP.Domain.Contracts.SalesModule.SalesInvoices;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Domain.Interfaces.SalesModule;
using mogaERP.Domain.Interfaces.SettingsModule;

namespace mogaERP.Services.Services.SalesModule
{
    public class SalesInvoiceService : ISalesInvoiceService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ILogger<SalesInvoiceService> _logger;
        private readonly IDailyRestrictionService _dailyRestrictionService;
        private readonly IMaterialIssuePermissionService _materialIssuePermissionService;
        private readonly ISettingsService _settingsService;
        public SalesInvoiceService(
            IUnitOfWork unitOfWork,
            ILogger<SalesInvoiceService> logger,
            IDailyRestrictionService dailyRestrictionService,
            IMaterialIssuePermissionService materialIssuePermissionService,
            ISettingsService settingsService
            )
        {
            _unitOfWork = unitOfWork;
            _logger = logger;
            _dailyRestrictionService = dailyRestrictionService;
            _materialIssuePermissionService = materialIssuePermissionService;
            _settingsService = settingsService;
        }

        public async Task<ApiResponse<SalesInvoiceResponse>> CreateAsync(SalesInvoiceRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var customer = await _unitOfWork.Repository<Customer>()
                    .GetByIdAsync(request.CustomerId, cancellationToken);

                if (customer == null)
                    return ApiResponse<SalesInvoiceResponse>.Failure(
                        new ErrorModel("العميل غير موجود", AppStatusCode.NotFound)
                    );

                Tax? tax = null;
                if (request.TaxId.HasValue)
                {
                    tax = await _unitOfWork.Repository<Tax>()
                        .GetByIdAsync(request.TaxId.Value, cancellationToken);
                }

                if (request.QuotationId.HasValue)
                {
                    var quotation = await _unitOfWork.Repository<SalesQuotation>()
                        .GetByIdAsync(request.QuotationId.Value, cancellationToken);

                    if (quotation == null)
                        return ApiResponse<SalesInvoiceResponse>.Failure(
                            new ErrorModel($"عرض الأسعار برقم {request.QuotationId.Value} غير موجود", AppStatusCode.NotFound)
                        );

                    if (quotation.CustomerId != request.CustomerId)
                        return ApiResponse<SalesInvoiceResponse>.Failure(
                            new ErrorModel("عميل الفاتورة لا يطابق عميل عرض الأسعار", AppStatusCode.Failed)
                        );
                }

                if (request.StoreId <= 0)
                    return ApiResponse<SalesInvoiceResponse>.Failure(
                        new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound)
                    );


                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var items = request.Items.Select(i => new InvoiceItem
                {
                    ItemId = i.ItemId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    WithholdingTaxId = i.WithholdingTaxId
                }).ToList();
                int? withHoldingTaxId = items.FirstOrDefault(i => i.WithholdingTaxId.HasValue)?.WithholdingTaxId;

                int? withHoldingTaxAccountId = null;

                if (withHoldingTaxId.HasValue)
                {
                    var withHoldingTax = await _unitOfWork.Repository<Tax>()
                        .GetByIdAsync(withHoldingTaxId.Value, cancellationToken);

                    withHoldingTaxAccountId = withHoldingTax?.AccountId;
                }
                //

                var invoice = new Invoice
                {
                    InvoiceNumber = await GenerateInvoiceNumber(cancellationToken),
                    Date = request.InvoiceDate,
                    CustomerId = request.CustomerId,
                    QuotationId = request.QuotationId,
                    RevenueTypeId = request.RevenueTypeId,
                    TaxId = request.TaxId,
                    Tax = tax,
                    IsTaxIncluded = true,
                    StoreId = request.StoreId,
                    Discount = request.Discount,
                    Description = request.Description,
                    Items = items
                };

                await CalculateInvoiceTotalsAsync(invoice, cancellationToken);
                await _unitOfWork.Repository<Invoice>().AddAsync(invoice, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var createdInvoice = await _unitOfWork.Repository<Invoice>()
                    .Query(x => x.Id == invoice.Id)
                    .Include(x => x.Items)
                        .ThenInclude(i => i.Item)
                    .FirstOrDefaultAsync(cancellationToken);

                // قيد الفاتورة نفسها
                var dailyRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    DocumentNumber = invoice.InvoiceNumber,
                    RestrictionType = RestrictionTypes.CompoundEntry,
                    AccountingGuidance = AccountingGuidances.Revenues,
                    RestrictionDate = invoice.Date,
                    Description = $"فاتورة مبيعات رقم {invoice.InvoiceNumber}",
                    Details =
                    [
                        new DailyRestrictionDetail
                        {
                            AccountId = customer.AccountId,
                            Debit = invoice.TotalWithTax,
                            Credit = 0,
                            Note = $"فاتورة مبيعات رقم {invoice.InvoiceNumber}",
                            From = customer.Name,
                            To = "المبيعات"
                        },
                        new DailyRestrictionDetail
                        {
                            AccountId = withHoldingTaxAccountId,
                            Debit = invoice.TotalWithholdingTax,
                            Credit = 0,
                            Note = $"ضريبة خصم فاتورة مبيعات رقم {invoice.InvoiceNumber}",
                            From = "مصلحة الضرائب",
                            To = customer.Name
                        },
                        new DailyRestrictionDetail
                        {
                            // الإيراد دائن
                            AccountId = invoice.RevenueTypeId,
                            Debit = 0,
                            Credit = invoice.Subtotal,
                            Note = $"إيراد فاتورة مبيعات رقم {invoice.InvoiceNumber}",
                            From = "الإيرادات",
                            To = "العميل"
                        },
                        new DailyRestrictionDetail
                        {
                            // الضريبة دائن
                            AccountId = tax?.AccountId,
                            Debit = 0,
                            Credit = invoice.TaxAmount,
                            Note = $"ضريبة مبيعات رقم {invoice.InvoiceNumber}",
                            From = "الضريبة المستحقة",
                            To = "المبيعات"
                        }
                    ]
                };

                await _unitOfWork.Repository<DailyRestriction>().AddAsync(dailyRestriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                // اذن صرف الأصناف للفاتورة

                var store = await _unitOfWork.Repository<Store>()
                    .GetByIdAsync(request.StoreId, cancellationToken);

                var permissionRequest = new MaterialIssuePermissionRequest
                {
                    PermissionDate = invoice.Date,
                    Type = MaterialIssueType.Sales.ToString(),
                    TargetId = customer.Id,
                    Notes = $"صرف بضاعة لفاتورة المبيعات رقم {invoice.InvoiceNumber}",
                    IsAutoIssue = true,
                    Items = createdInvoice.Items.Select(i => new MaterialIssueItemRequest
                    {
                        ItemId = i.ItemId,
                        Unit = "",
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        TotalPrice = i.Quantity * i.Item.AverageCost

                    }).ToList(),

                    StoreId = request.StoreId,
                    DisbursementRequestId = null,
                };
                var totalCost = createdInvoice.Items.Sum(i => i.Quantity * i.Item.AverageCost);
                var settingsResult = await _settingsService.GetAsync(cancellationToken);
                var COGSAccountId = settingsResult.Result?.COGSAccountId;
                // قيد اذن الصرف
                var permissionDailyRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    DocumentNumber = invoice.InvoiceNumber,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    AccountingGuidance = AccountingGuidances.Stores,
                    RestrictionDate = invoice.Date,
                    Description = $"صرف بضاعة لفاتورة المبيعات رقم {invoice.InvoiceNumber}",
                    Details =
                    [
                        new DailyRestrictionDetail
                        {
                            AccountId = COGSAccountId,
                            Debit = totalCost,
                            Credit = 0,
                            Note = $"من حـ/ تكلفة البضاعة المباعة - إذن صرف ",
                            From = "تكلفة البضاعة المباعة",
                            To = "المخزن"
                        },
                        new DailyRestrictionDetail
                        {
                            AccountId = store?.AccountId,
                            Debit = 0,
                            Credit = totalCost,
                            Note = $"إلى حـ/ المخزن - إذن صرف ",
                            From = "المخزن",
                            To = "تكلفة البضاعة المباعة",
                        }
                    ]
                };

                var createdPermission = await _materialIssuePermissionService.CreateAsyncV2(permissionRequest, permissionDailyRestriction, cancellationToken);

                if (!createdPermission.IsSuccess)
                {
                    return ApiResponse<SalesInvoiceResponse>.Failure(
                        new ErrorModel(createdPermission.Message, AppStatusCode.Failed)
                    );
                }

                // Link everything together
                invoice.DailyRestrictionId = dailyRestriction.Id;
                invoice.MaterialIssuePermissionId = createdPermission?.Result?.Id;
                _unitOfWork.Repository<Invoice>().Update(invoice);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var spec = new SalesInvoiceSpecification(invoice.Id);
                var created = await _unitOfWork.Repository<Invoice>()
                    .GetEntityWithSpecAsync(spec, cancellationToken);

                if (created == null)
                    return ApiResponse<SalesInvoiceResponse>.Failure(
                        new ErrorModel("حدث خطأ أثناء إنشاء الفاتورة", AppStatusCode.Failed)
                    );

                var response = MapToResponse(created);
                return ApiResponse<SalesInvoiceResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error creating invoice - " + ex.Message);
                return ApiResponse<SalesInvoiceResponse>.Failure(
                    new ErrorModel("حدث خطأ غير متوقع أثناء إنشاء الفاتورة", AppStatusCode.Failed)
                );
            }
        }

        public async Task<ApiResponse<SalesInvoiceResponse>> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new SalesInvoiceSpecification(id);
                var invoice = await _unitOfWork.Repository<Invoice>().GetEntityWithSpecAsync(spec, cancellationToken);

                if (invoice == null)
                    return ApiResponse<SalesInvoiceResponse>.Failure(AppErrors.NotFound);

                var items = invoice.Items.Select(it => new SalesInvoiceItemResponse
                {
                    ItemId = it.ItemId,
                    ItemName = it.Item?.Name ?? string.Empty,
                    Quantity = it.Quantity,
                    UnitPrice = it.UnitPrice,
                    LineTotal = it.LineTotal,
                    WithholdingTaxId = it.WithholdingTaxId,
                    WithholdingTaxName = it.WithholdingTax?.Name ?? string.Empty,
                    WithholdingTaxPercentage = it.WithholdingTax?.Percentage ?? 0,
                    ItemWithholdingTaxAmount = it.ItemWithholdingTaxAmount
                }).ToList();

                var response = new SalesInvoiceResponse
                {
                    Id = invoice.Id,
                    InvoiceNumber = invoice.InvoiceNumber,
                    InvoiceDate = invoice.Date.HasValue ? invoice.Date.Value : default(DateTime),                    CustomerId = invoice.CustomerId,
                    CustomerName = invoice.Customer?.Name ?? string.Empty,
                    CustomerData = new CustomerResponse
                    {
                        Id = invoice.Customer?.Id ?? 0,
                        Name = invoice.Customer?.Name ?? string.Empty,
                        Address = invoice.Customer?.Address,
                        TaxNumber = invoice.Customer?.TaxNumber,
                        CommercialRegistration = invoice.Customer?.CommercialRegistration,
                        Email = invoice.Customer?.Email
                    },
                    QuotationId = invoice.QuotationId,
                    QuotationNumber = invoice.Quotation?.QuotationNumber,
                    RevenueTypeId = invoice.RevenueTypeId,
                    RevenueTypeName = invoice.RevenueType?.NameAR ?? string.Empty,
                    TaxId = invoice.TaxId,
                    TaxName = invoice.Tax?.Name,
                    TaxPercentage = invoice.Tax?.Percentage ?? 0,
                    IsTaxIncluded = invoice.IsTaxIncluded,
                    Discount = Math.Round(invoice.Discount, 2),
                    HasReturns = invoice.HasReturns,
                    ReturnId = invoice.ReturnId,
                    ReturnNumber = invoice.SalesReturns?.ReturnNumber,
                    StoreId = invoice.StoreId,
                    IsDeleted = invoice.IsDeleted,
                    Total = Math.Round(invoice.Total, 2),
                    Subtotal = Math.Round(invoice.Subtotal, 2),
                    TotalWithholdingTax = Math.Round(invoice.TotalWithholdingTax, 2),
                    TaxAmount = Math.Round(invoice.TaxAmount, 2),
                    TotalWithTax = Math.Round(invoice.TotalWithTax, 2),
                    Status = invoice.Status.ToString(),
                    PaidAmount = Math.Round(invoice.PaidAmount, 2),
                    RemainingAmount = Math.Round(invoice.RemainingAmount, 2),
                    Payments = invoice.Payments?.Select(p => new SalesInvoicePaymentResponse
                    {
                        Amount = Math.Round(p.Amount, 2),
                        PaymentDate = p.PaymentDate,
                        Method = p.PaymentType.ToString(),
                        DocumentNumber = p.DocumentNumber
                    }).ToList() ?? new List<SalesInvoicePaymentResponse>(),

                    Items = items,
                    DailyRestrictionId = invoice.DailyRestrictionId,
                    DailyRestrictionNumber = invoice.DailyRestriction?.RestrictionNumber,
                    MaterialIssuePermissionId = invoice.MaterialIssuePermissionId,
                    MaterialIssuePermissionNumber = invoice.MaterialIssuePermission?.PermissionNumber,
                };

                return ApiResponse<SalesInvoiceResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoice details");
                return ApiResponse<SalesInvoiceResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<PagedResponse<SalesInvoiceResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var spec = new SalesInvoiceSpecification(request);
                var invoices = await _unitOfWork.Repository<Invoice>().ListAsync(spec, cancellationToken);

                var countSpec = new SalesInvoiceSpecification(request);
                countSpec.DisablePagination();
                var totalCount = await _unitOfWork.Repository<Invoice>().CountBySpecAsync(countSpec, cancellationToken);

                var result = invoices.Select(inv => new SalesInvoiceResponse
                {
                    Id = inv.Id,
                    InvoiceNumber = inv.InvoiceNumber,
                    InvoiceDate = inv.Date.HasValue ? inv.Date.Value : default(DateTime),
                    CustomerId = inv.CustomerId,
                    CustomerName = inv.Customer?.Name ?? string.Empty,
                    RevenueTypeId = inv.RevenueTypeId,
                    RevenueTypeName = inv.RevenueType?.NameAR ?? string.Empty,
                    QuotationId = inv.QuotationId,
                    QuotationNumber = inv.Quotation?.QuotationNumber,
                    HasReturns = inv.HasReturns,
                    ReturnId = inv.ReturnId,
                    ReturnNumber = inv.SalesReturns?.ReturnNumber,
                    TaxId = inv.TaxId,
                    TaxName = inv.Tax?.Name,
                    TaxPercentage = inv.Tax?.Percentage ?? 0,
                    IsTaxIncluded = inv.IsTaxIncluded,
                    Discount = Math.Round(inv.Discount, 2),
                    Total = Math.Round(inv.Total, 2),
                    StoreId = inv.StoreId,
                    Subtotal = Math.Round(inv.Subtotal, 2),
                    TotalWithholdingTax = Math.Round(inv.TotalWithholdingTax, 2),
                    TaxAmount = Math.Round(inv.TaxAmount, 2),
                    TotalWithTax = Math.Round(inv.TotalWithTax, 2),
                    Status = inv.Status.ToString(),
                    PaidAmount = Math.Round(inv.PaidAmount, 2),
                    RemainingAmount = Math.Round(inv.RemainingAmount, 2),
                    IsDeleted = inv.IsDeleted,
                    Items = inv.Items?.Select(i => new SalesInvoiceItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item?.Name ?? string.Empty,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        LineTotal = i.LineTotal,
                        WithholdingTaxId = i.WithholdingTaxId,
                        WithholdingTaxName = i.WithholdingTax?.Name ?? string.Empty,
                        WithholdingTaxPercentage = i.WithholdingTax?.Percentage ?? 0,
                        ItemWithholdingTaxAmount = i.ItemWithholdingTaxAmount
                    }).ToList() ?? new List<SalesInvoiceItemResponse>()
                }).ToList();

                return ApiResponse<PagedResponse<SalesInvoiceResponse>>.Success(
                    AppErrors.Success,
                    new PagedResponse<SalesInvoiceResponse>(result, totalCount, request.PageNumber, request.PageSize)
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching invoices");
                return ApiResponse<PagedResponse<SalesInvoiceResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<SalesInvoiceResponse>> UpdateAsync(int id, SalesInvoiceRequest request, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _unitOfWork.Repository<Invoice>()
                    .Query(x => x.Id == id && !x.IsDeleted)
                    .Include(x => x.Items)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existing == null)
                    return ApiResponse<SalesInvoiceResponse>.Failure(
                        new ErrorModel("الفاتورة غير موجودة", AppStatusCode.NotFound)
                    );

                var customer = await _unitOfWork.Repository<Customer>()
                    .GetByIdAsync(request.CustomerId, cancellationToken);

                if (customer == null)
                    return ApiResponse<SalesInvoiceResponse>.Failure(
                        new ErrorModel("العميل غير موجود", AppStatusCode.NotFound)
                    );

                Tax? tax = null;
                if (request.TaxId.HasValue)
                {
                    tax = await _unitOfWork.Repository<Tax>()
                        .GetByIdAsync(request.TaxId.Value, cancellationToken);
                }

                var store = await _unitOfWork.Repository<Store>()
                    .GetByIdAsync(request.StoreId, cancellationToken);

                if (store == null)
                    return ApiResponse<SalesInvoiceResponse>.Failure(
                        new ErrorModel("المخزن غير موجود", AppStatusCode.NotFound)
                    );

                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var oldItems = await _unitOfWork.Repository<InvoiceItem>()
                    .Query(x => x.InvoiceId == existing.Id)
                    .ToListAsync(cancellationToken);
                _unitOfWork.Repository<InvoiceItem>().RemoveRange(oldItems);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var items = request.Items.Select(i => new InvoiceItem
                {
                    ItemId = i.ItemId,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    WithholdingTaxId = i.WithholdingTaxId
                }).ToList();

                existing.Items = items;

                int? withHoldingTaxId = items.FirstOrDefault(i => i.WithholdingTaxId.HasValue)?.WithholdingTaxId;
                int? withHoldingTaxAccountId = null;

                if (withHoldingTaxId.HasValue)
                {
                    var withHoldingTax = await _unitOfWork.Repository<Tax>()
                        .GetByIdAsync(withHoldingTaxId.Value, cancellationToken);

                    withHoldingTaxAccountId = withHoldingTax?.AccountId;
                }

                existing.Date = request.InvoiceDate;
                existing.CustomerId = request.CustomerId;
                existing.QuotationId = request.QuotationId;
                existing.RevenueTypeId = request.RevenueTypeId;
                existing.TaxId = request.TaxId;
                existing.Tax = tax;
                existing.StoreId = request.StoreId;
                existing.IsTaxIncluded = true;
                existing.Discount = request.Discount;
                existing.Description = request.Description;

                await CalculateInvoiceTotalsAsync(existing, cancellationToken);
                _unitOfWork.Repository<Invoice>().Update(existing);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var invoiceRestriction = await _unitOfWork.Repository<DailyRestriction>()
                    .Query(x => x.Id == existing.DailyRestrictionId)
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(cancellationToken);

                if (invoiceRestriction != null)
                {
                    _unitOfWork.Repository<DailyRestrictionDetail>().RemoveRange(invoiceRestriction.Details);
                    await _unitOfWork.CompleteAsync(cancellationToken);

                    invoiceRestriction.RestrictionDate = existing.Date;
                    invoiceRestriction.Description = $"فاتورة مبيعات رقم {existing.InvoiceNumber}";

                    invoiceRestriction.Details = new List<DailyRestrictionDetail>
                    {
                        new()
                        {
                            AccountId = customer.AccountId,
                            Debit = existing.TotalWithTax,
                            Credit = 0,
                            Note = $"فاتورة مبيعات رقم {existing.InvoiceNumber}",
                            From = customer.Name,
                            To = "المبيعات"
                        },
                        new()
                        {
                            AccountId = withHoldingTaxAccountId,
                            Debit = existing.TotalWithholdingTax,
                            Credit = 0,
                            Note = $"ضريبة خصم فاتورة مبيعات رقم {existing.InvoiceNumber}",
                            From = customer.Name,
                            To = "مصلحة الضرائب"
                        },
                        new()
                        {
                            AccountId = existing.RevenueTypeId,
                            Debit = 0,
                            Credit = existing.Subtotal,
                            Note = $"إيراد فاتورة مبيعات رقم {existing.InvoiceNumber}",
                            From = "الإيرادات",
                            To = "العميل"
                        },
                        new()
                        {
                            AccountId = tax?.AccountId,
                            Debit = 0,
                            Credit = existing.TaxAmount,
                            Note = $"ضريبة مبيعات رقم {existing.InvoiceNumber}",
                            From = "الضريبة المستحقة",
                            To = "المبيعات"
                        }
                    };

                    _unitOfWork.Repository<DailyRestriction>().Update(invoiceRestriction);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                var permission = await _unitOfWork.Repository<MaterialIssuePermission>()
                    .Query(x => x.Id == existing.MaterialIssuePermissionId && !x.IsDeleted)
                    .Include(x => x.Items)
                    .ThenInclude(i => i.Batches)
                    .FirstOrDefaultAsync(cancellationToken);

                if (permission != null)
                {
                    var oldBatches = permission.Items.SelectMany(i => i.Batches).ToList();
                    if (oldBatches.Any())
                    {
                        _unitOfWork.Repository<MaterialIssueBatch>().RemoveRange(oldBatches);
                        await _unitOfWork.CompleteAsync(cancellationToken);
                    }

                    _unitOfWork.Repository<MaterialIssueItem>().RemoveRange(permission.Items);
                    await _unitOfWork.CompleteAsync(cancellationToken);

                    permission.PermissionDate = existing.Date;
                    permission.Notes = $"صرف بضاعة محدثة لفاتورة المبيعات رقم {existing.InvoiceNumber}";
                    permission.StoreId = request.StoreId;

                    var createdInvoiceItems = await _unitOfWork.Repository<InvoiceItem>()
                        .Query(x => x.InvoiceId == existing.Id)
                        .Include(x => x.Item)
                        .ToListAsync(cancellationToken);

                    permission.Items = createdInvoiceItems.Select(invItem => new MaterialIssueItem
                    {
                        ItemId = invItem.ItemId,
                        Unit = "",
                        Quantity = invItem.Quantity,
                        UnitPrice = invItem.UnitPrice,
                        TotalPrice = invItem.Quantity * invItem.Item.AverageCost
                    }).ToList();

                    _unitOfWork.Repository<MaterialIssuePermission>().Update(permission);
                    await _unitOfWork.CompleteAsync(cancellationToken);

                    var totalCost = createdInvoiceItems.Sum(i => i.Quantity * i.Item.AverageCost);

                    var permissionRestriction = await _unitOfWork.Repository<DailyRestriction>()
                        .Query(x => x.DocumentNumber == existing.InvoiceNumber && x.Description.Contains("إذن صرف"))
                        .Include(x => x.Details)
                        .FirstOrDefaultAsync(cancellationToken);
                    var settingsResult = await _settingsService.GetAsync(cancellationToken);
                    var COGSAccountId = settingsResult.Result?.COGSAccountId;
                    if (permissionRestriction != null)
                    {
                        _unitOfWork.Repository<DailyRestrictionDetail>().RemoveRange(permissionRestriction.Details);
                        await _unitOfWork.CompleteAsync(cancellationToken);

                        permissionRestriction.RestrictionDate = existing.Date;
                        permissionRestriction.Description = $"تحديث إذن صرف لفاتورة مبيعات رقم {existing.InvoiceNumber}";
                        permissionRestriction.Details = new List<DailyRestrictionDetail>
                        {
                            new()
                            {
                                AccountId = COGSAccountId,
                                Debit = totalCost,
                                Credit = 0,
                                Note = $"من حـ/ تكلفة البضاعة المباعة - إذن صرف ",
                                From = "تكلفة البضاعة المباعة",
                                To = "المخزن"
                            },
                            new()
                            {
                                AccountId = store.AccountId,
                                Debit = 0,
                                Credit = totalCost,
                                Note = $"إلى حـ/ المخزن - إذن صرف ",
                                From = "المخزن",
                                To = "تكلفة البضاعة المباعة"
                            }
                        };

                        _unitOfWork.Repository<DailyRestriction>().Update(permissionRestriction);
                        await _unitOfWork.CompleteAsync(cancellationToken);
                    }
                }

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var spec = new SalesInvoiceSpecification(existing.Id);
                var updated = await _unitOfWork.Repository<Invoice>()
                    .GetEntityWithSpecAsync(spec, cancellationToken);

                var response = MapToResponse(updated);
                return ApiResponse<SalesInvoiceResponse>.Success(AppErrors.UpdateSuccess, response);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "Error updating invoice - " + ex.Message);

                var fullError = ex.InnerException?.Message ?? ex.Message;

                return ApiResponse<SalesInvoiceResponse>.Failure(
                    new ErrorModel($"حدث خطأ أثناء التحديث: {fullError}", AppStatusCode.Failed)
                );
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                var existing = await _unitOfWork.Repository<Invoice>().GetByIdAsync(id, cancellationToken);
                if (existing == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                existing.IsDeleted = !existing.IsDeleted;
                _unitOfWork.Repository<Invoice>().Update(existing);
                await _unitOfWork.CompleteAsync(cancellationToken);

                return ApiResponse<string>.Success(AppErrors.DeleteSuccess);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting invoice {Id}", id);
                return ApiResponse<string>.Failure(AppErrors.TransactionFailed);
            }
        }

        // Helpers
        private SalesInvoiceResponse MapToResponse(Invoice invoice)
        {
            return new SalesInvoiceResponse
            {
                Id = invoice.Id,
                InvoiceNumber = invoice.InvoiceNumber,
                InvoiceDate = invoice.Date.HasValue ? invoice.Date.Value : default(DateTime),
                QuotationId = invoice.QuotationId,
                QuotationNumber = invoice.Quotation?.QuotationNumber,
                RevenueTypeId = invoice.RevenueTypeId,
                RevenueTypeName = invoice.RevenueType?.NameAR ?? string.Empty,
                TaxId = invoice.TaxId,
                TaxName = invoice.Tax?.Name,
                TaxPercentage = invoice.Tax?.Percentage,
                IsTaxIncluded = invoice.IsTaxIncluded,
                IsDeleted = invoice.IsDeleted,
                Discount = invoice.Discount,
                CustomerData = invoice.Customer != null ? new CustomerResponse
                {
                    Id = invoice.Customer.Id,
                    Name = invoice.Customer.Name,
                    Address = invoice.Customer.Address,
                    CommercialRegistration = invoice.Customer.CommercialRegistration,
                    Email = invoice.Customer.Email,
                    TaxNumber = invoice.Customer.TaxNumber,
                } : new(),

                Items = invoice.Items.Select(i => new SalesInvoiceItemResponse
                {
                    ItemId = i.ItemId,
                    ItemName = i.Item?.Name ?? string.Empty,
                    Quantity = i.Quantity,
                    UnitPrice = i.UnitPrice,
                    WithholdingTaxId = i.WithholdingTaxId,
                    WithholdingTaxName = i.WithholdingTax?.Name,
                    WithholdingTaxPercentage = i.WithholdingTax?.Percentage,
                    ItemWithholdingTaxAmount = i.ItemWithholdingTaxAmount,
                    LineTotal = i.LineTotal
                }).ToList(),

                Total = invoice.Total,
                Subtotal = invoice.Subtotal,
                TotalWithholdingTax = invoice.TotalWithholdingTax,
                TaxAmount = invoice.TaxAmount,
                TotalWithTax = invoice.TotalWithTax,
                Status = invoice.Status.ToString(),
                PaidAmount = invoice.PaidAmount,
                RemainingAmount = invoice.RemainingAmount,

                Payments = invoice.Payments.Select(p => new SalesInvoicePaymentResponse
                {
                    Amount = p.Amount,
                    PaymentDate = p.PaymentDate,
                    Method = p.PaymentType.ToString(),

                }).ToList()
            };
        }



        private async Task<string> GenerateInvoiceNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<Invoice>()
                .CountAsync(x => x.Date.HasValue && x.Date.Value.Year == year, cancellationToken);

            return $"INV-{year}-{(count + 1):D5}";
        }

        private async Task CalculateInvoiceTotalsAsync(Invoice invoice, CancellationToken cancellationToken = default)
        {
            decimal total = 0m;
            decimal totalWithholdingTax = 0m;

            var items = invoice.Items ?? new List<InvoiceItem>();

            foreach (var item in items)
            {
                var lineTotal = item.Quantity * item.UnitPrice;
                item.LineTotal = Math.Round(lineTotal, 2);

                decimal itemWithholdingTaxAmount = 0m;
                if (item.WithholdingTaxId.HasValue)
                {
                    var wt = await _unitOfWork.Repository<Tax>()
                        .GetByIdAsync(item.WithholdingTaxId.Value, cancellationToken);

                    if (wt != null)
                    {
                        item.WithholdingTax = wt;
                        itemWithholdingTaxAmount = Math.Round(lineTotal * (wt.Percentage / 100m), 2);
                    }
                }

                item.ItemWithholdingTaxAmount = itemWithholdingTaxAmount;

                total += lineTotal;
                totalWithholdingTax += itemWithholdingTaxAmount;
            }

            invoice.Total = Math.Round(total, 2);
            invoice.TotalWithholdingTax = Math.Round(totalWithholdingTax, 2);

            invoice.Subtotal = Math.Round(invoice.Total - invoice.Discount, 2);

            decimal taxAmount = 0m;
            var taxPercentage = invoice.Tax?.Percentage ?? 0m;
            if (taxPercentage > 0 && invoice.IsTaxIncluded)
            {
                taxAmount = Math.Round(invoice.Subtotal * (taxPercentage / 100m), 2);
            }
            else
            {
                taxAmount = 0m;
            }

            invoice.TaxAmount = taxAmount;

            invoice.TotalWithTax = Math.Round(invoice.Subtotal - invoice.TotalWithholdingTax + taxAmount, 2);

            invoice.PaidAmount = invoice.Payments?.Sum(p => p.Amount) ?? 0m;
            invoice.RemainingAmount = Math.Round(invoice.TotalWithTax - invoice.PaidAmount, 2);
        }

    }
}
