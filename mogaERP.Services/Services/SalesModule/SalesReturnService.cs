using Microsoft.Extensions.Logging;
using mogaERP.Domain.Contracts.AccountingModule.DailyRestriction;
using mogaERP.Domain.Contracts.InventoryModule.ReceiptPermissions;
using mogaERP.Domain.Contracts.SalesModule.SalesReturns;
using mogaERP.Domain.Entities;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.InventoryModule;
using mogaERP.Domain.Interfaces.SalesModule;
using mogaERP.Domain.Interfaces.SettingsModule;
using System.Security;

namespace mogaERP.Services.Services.SalesModule
{
    public class SalesReturnService(IUnitOfWork unitOfWork, ILogger<SalesReturns> logger, IReceiptPermissionService receiptPermissionService , IDailyRestrictionService dailyRestrictionService , ISettingsService settingsService) : ISalesReturnService
    {
        private readonly IUnitOfWork _unitOfWork = unitOfWork;
        private readonly ILogger<SalesReturns> _logger = logger;
        private readonly IReceiptPermissionService _receiptPermissionService = receiptPermissionService;
        private readonly IDailyRestrictionService _dailyRestrictionService = dailyRestrictionService;
        private readonly ISettingsService _settingsService = settingsService;
        public async Task<ApiResponse<SalesReturnResponse>> CreateAsync(SalesReturnRequest request, CancellationToken cancellationToken = default)
        {
            var settingsResult = await _settingsService.GetAsync(cancellationToken);
            var salesReturnAccountId = settingsResult.Result?.SalesReturnAccountId;
            var costReturnedAccountId = settingsResult.Result?.COGSReturnAccountId;
            var vatRefundAccountId = settingsResult.Result?.VATReturnAccountId;
            //const int salesReturnAccountId = 15;   // مردودات المبيعات
            //const int costReturnedAccountId = 64;  // تكلفة البضاعة المرتجعة
            //const int vatRefundAccountId = 69;     // ضريبة القيمة المضافة المستردة 

            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var customer = await _unitOfWork.Repository<Customer>()
                    .GetByIdAsync(request.CustomerId, cancellationToken);
                if (customer == null)
                    return ApiResponse<SalesReturnResponse>.Failure(new ErrorModel("العميل غير موجود", AppStatusCode.NotFound));

                if (!customer.AccountId.HasValue || customer.AccountId.Value == 0)
                    return ApiResponse<SalesReturnResponse>.Failure(new ErrorModel("حساب العميل غير مرتبط", AppStatusCode.NotFound));

                var invoice = await _unitOfWork.Repository<Invoice>()
                    .Query(x => x.Id == request.InvoiceId && !x.IsDeleted)
                    .Include(x => x.Items)
                    .ThenInclude(i => i.Item)
                    .FirstOrDefaultAsync(cancellationToken);

                if (invoice == null)
                    return ApiResponse<SalesReturnResponse>.Failure(new ErrorModel("الفاتورة الأصلية غير موجودة", AppStatusCode.NotFound));

                if (invoice.CustomerId != request.CustomerId)
                    return ApiResponse<SalesReturnResponse>.Failure(new ErrorModel("العميل لا يطابق الفاتورة الأصلية", AppStatusCode.NotFound));

                //if (invoice.HasReturns)
                //    return ApiResponse<SalesReturnResponse>.Failure(new ErrorModel("هذه الفاتورة لها مرتجع سابق", AppStatusCode.Failed));

                foreach (var item in request.Items)
                {
                    var soldItem = invoice.Items.FirstOrDefault(x => x.ItemId == item.ItemId);
                    if (soldItem == null)
                        return ApiResponse<SalesReturnResponse>.Failure(new ErrorModel($"الصنف {item.ItemId} غير موجود في الفاتورة الأصلية", AppStatusCode.NotFound));

                    if (item.Quantity > soldItem.Quantity)
                        return ApiResponse<SalesReturnResponse>.Failure(new ErrorModel($"لا يمكن ارتجاع كمية أكبر من المباعة للصنف {item.ItemId}", AppStatusCode.NotFound));
                }

                var returnNumber = await GenerateReturnNumber(cancellationToken);

                var salesReturn = new SalesReturns
                {
                    ReturnNumber = returnNumber,
                    Date = request.ReturnDate,
                    CustomerId = request.CustomerId,
                    InvoiceId = request.InvoiceId,
                    Description = request.Description,
                    Items = request.Items.Select(i =>
                    {
                        var baseTotal = i.Quantity * i.UnitPrice;
                        return new ReturnItem
                        {
                            ItemId = i.ItemId,
                            Quantity = i.Quantity,
                            UnitPrice = i.UnitPrice,
                            TotalPrice = baseTotal,
                            WithholdingTaxPercentage = i.WithholdingTaxPercentage,
                            TaxPercentage = i.TaxPercentage,
                            WithholdingTaxId = i.WithholdingTaxId
                        };
                    }).ToList()
                };

                var totalBeforeTax = salesReturn.Items.Sum(x => x.TotalPrice);
                var totalTax = salesReturn.Items.Sum(x => Math.Round(x.TotalPrice * (x.TaxPercentage / 100m), 2));
                var totalWithholding = salesReturn.Items.Sum(x => Math.Round(x.TotalPrice * (x.WithholdingTaxPercentage / 100m), 2));
                var totalAmount = Math.Round(totalBeforeTax + totalTax + totalWithholding, 2);
                salesReturn.TotalAmount = totalAmount;

                await _unitOfWork.Repository<SalesReturns>().AddAsync(salesReturn, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                invoice.HasReturns = true;
                invoice.ReturnId = salesReturn.Id;
                _unitOfWork.Repository<Invoice>().Update(invoice);
                await _unitOfWork.CompleteAsync(cancellationToken);
                int? withHoldingTaxId = salesReturn.Items.FirstOrDefault(i => i.WithholdingTaxId.HasValue)?.WithholdingTaxId;

                int? withHoldingTaxAccountId = null;

                if (withHoldingTaxId.HasValue)
                {
                    var withHoldingTax = await _unitOfWork.Repository<Tax>()
                        .GetByIdAsync(withHoldingTaxId.Value, cancellationToken);
                    withHoldingTaxAccountId = withHoldingTax?.AccountId;
                }

                decimal netAmountDue = (totalBeforeTax + totalTax) - totalWithholding;

                var salesReturnRestriction = new DailyRestriction
                {
                    RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                    DocumentNumber = salesReturn.ReturnNumber,
                    RestrictionType = RestrictionTypes.DoubleEntry,
                    AccountingGuidance = AccountingGuidances.Revenues,
                    RestrictionDate = request.ReturnDate,
                    Description = $"مرتجع مبيعات رقم {salesReturn.ReturnNumber} للعميل {customer.Name}",
                    Details = [
                        new DailyRestrictionDetail
                            {
                                AccountId = salesReturnAccountId,
                                CostCenterId = null,
                                Debit = totalBeforeTax,
                                Credit = 0,
                                Note = $"مردودات مبيعات عن مرتجع رقم {salesReturn.ReturnNumber} للعميل {customer.Name} بقيمة {totalBeforeTax:N2}",
                                From = customer.Name,
                                To = "مردودات المبيعات"
                            },
                            new DailyRestrictionDetail
                            {
                                AccountId = vatRefundAccountId,
                                CostCenterId = null,
                                Debit = totalTax,
                                Credit = 0,
                                Note = $"ضريبة مستردة عن مرتجع مبيعات رقم {salesReturn.ReturnNumber} بقيمة {totalTax:N2}",
                                From = customer.Name,
                                To = "الضريبة المستردة"
                            },
                            new DailyRestrictionDetail
                            {
                                AccountId = customer.AccountId.Value,
                                CostCenterId = null,
                                Debit = 0,
                                Credit = netAmountDue,
                                Note = $"رصيد مستحق للعميل {customer.Name} عن مرتجع مبيعات رقم {salesReturn.ReturnNumber} بقيمة {netAmountDue:N2}",
                                From = "مردودات المبيعات",
                                To = customer.Name
                            }
                    ]
                };

                if (totalWithholding > 0 && withHoldingTaxAccountId.HasValue)
                {
                    salesReturnRestriction.Details.Add(new DailyRestrictionDetail
                    {
                        AccountId = withHoldingTaxAccountId.Value,
                        CostCenterId = null,
                        Debit = 0,
                        Credit = totalWithholding,
                        Note = $"ضريبة مسحوبة عن مرتجع مبيعات رقم {salesReturn.ReturnNumber} بقيمة {totalWithholding:N2}",
                        From = customer.Name,
                        To = "الضريبة المسحوبة"
                    });
                }
                await _unitOfWork.Repository<DailyRestriction>().AddAsync(salesReturnRestriction, cancellationToken);
                await _unitOfWork.CompleteAsync(cancellationToken);

                decimal totalCost = 0m;
                var receiptItems = new List<ReceiptPermissionItemRequest>();

                foreach (var rItem in salesReturn.Items)
                {
                    var soldItem = invoice.Items.First(x => x.ItemId == rItem.ItemId);

                    var itemEntity = await _unitOfWork.Repository<Item>().GetByIdAsync(rItem.ItemId, cancellationToken);
                    decimal itemCost = itemEntity?.AverageCost ?? 0;

                    if (itemCost == 0)
                    {
                        _logger.LogWarning("سعر التكلفة للصنف {ItemId} يساوي صفر، سيتم استخدام سعر البيع كبديل", rItem.ItemId);
                        itemCost = soldItem.UnitPrice;
                    }

                    totalCost += rItem.Quantity * itemCost;

                    receiptItems.Add(new ReceiptPermissionItemRequest
                    {
                        ItemId = rItem.ItemId,
                        Quantity = rItem.Quantity,
                        UnitPrice = itemCost,
                        TotalPrice = rItem.Quantity * itemCost
                    });
                }
                if (!customer.AccountId.HasValue || customer.AccountId.Value == 0)
                {
                    throw new Exception($"حساب العميل {customer.Name} غير مرتبط بشكل صحيح");
                }
                var receiptPermission = new ReceiptPermissionRequest
                {
                    ReceiptType = ReceiptType.SalesReturn,
                    TargetId = invoice.CustomerId,
                    StoreId = invoice.StoreId,
                    DocumentNumber = salesReturn.ReturnNumber,
                    PermissionDate = request.ReturnDate,
                    PurchaseOrderId = null,
                    Notes = $"إذن استلام ناتج عن مرتجع مبيعات رقم {salesReturn.ReturnNumber}",
                    Items = receiptItems
                };
                _logger.LogInformation("قبل إرسال إذن الاستلام - ReceiptType: {ReceiptType}, قيمة الـ Enum: {EnumValue}",
                receiptPermission.ReceiptType, (int)receiptPermission.ReceiptType);

                if (receiptPermission.ReceiptType != ReceiptType.SalesReturn)
                {
                    _logger.LogWarning("ReceiptType غير متوقع: {ActualType}, المتوقع: {ExpectedType}",
                        receiptPermission.ReceiptType, ReceiptType.SalesReturn);
                    return ApiResponse<SalesReturnResponse>.Failure(new ErrorModel("نوع إذن الاستلام غير صحيح", AppStatusCode.Failed));
                }

                var receiptResult = await _receiptPermissionService.CreateWithoutRestrictionAsync( receiptPermission , salesReturnRestriction.Id ,cancellationToken);
                if (receiptResult.IsSuccess && receiptResult.Result != null)
                {
                    salesReturn.ReceiptPermissionId = receiptResult.Result.Id;
                    _unitOfWork.Repository<SalesReturns>().Update(salesReturn);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                } else
                    throw new Exception($"فشل إنشاء إذن الاستلام: {receiptResult.Message}");

                if (totalCost > 0)
                {
                    var storeEntity = await _unitOfWork.Repository<Store>().GetByIdAsync(invoice.StoreId, cancellationToken);
                    if (storeEntity == null)
                        throw new Exception($"المخزن {invoice.StoreId} غير موجود");

                    var storeAccountId = storeEntity.AccountId;
                    if (storeAccountId == 0)
                        throw new Exception($"حساب المخزون غير موجود للمخزن {invoice.StoreId}");

                    var receiptRestriction = new DailyRestriction
                    {
                        RestrictionNumber = await _dailyRestrictionService.GenerateRestrictionNumberAsync(cancellationToken),
                        DocumentNumber = salesReturn.ReturnNumber,
                        RestrictionType = RestrictionTypes.DoubleEntry,
                        AccountingGuidance = AccountingGuidances.Stores,
                        RestrictionDate = DateTime.Now,
                        Description = $"قيد إذن استلام مرتجع مبيعات رقم {salesReturn.ReturnNumber}",
                        Details = [
                            new DailyRestrictionDetail
                    {
                        AccountId = storeAccountId,
                        CostCenterId = null,
                        Debit = Math.Round(totalCost, 2),
                        Credit = 0,
                        Note = $"مدين: زيادة مخزون ناتج عن مرتجع مبيعات رقم {salesReturn.ReturnNumber} بقيمة {totalCost:N2}",
                        From = "تكلفة البضاعة المرتجعة",
                        To = storeEntity.Name
                    },
                    new DailyRestrictionDetail
                    {
                        AccountId = costReturnedAccountId,
                        CostCenterId = null,
                        Debit = 0,
                        Credit = Math.Round(totalCost, 2),
                        Note = $"دائن: تكلفة البضاعة المرتجعة لمرتجع مبيعات رقم {salesReturn.ReturnNumber} بقيمة {totalCost:N2}",
                        From = storeEntity.Name,
                        To = "تكلفة البضاعة المرتجعة"
                    }
                        ]
                    };

                    await _unitOfWork.Repository<DailyRestriction>().AddAsync(receiptRestriction, cancellationToken);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                salesReturn.DailyRestrictionId = salesReturnRestriction.Id;

                if (receiptResult.IsSuccess && receiptResult.Result != null)
                {
                    salesReturn.ReceiptPermissionId = receiptResult.Result.Id;
                }

                _unitOfWork.Repository<SalesReturns>().Update(salesReturn);
                await _unitOfWork.CompleteAsync(cancellationToken);

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var createdReturn = await _unitOfWork.Repository<SalesReturns>()
                    .Query()
                    .Include(r => r.Customer)
                    .Include(r => r.Invoice)
                    .Include(r => r.Items).ThenInclude(i => i.Item)
                    .FirstOrDefaultAsync(r => r.Id == salesReturn.Id, cancellationToken);

                if (createdReturn == null)
                    return ApiResponse<SalesReturnResponse>.Failure(AppErrors.NotFound);

                var itemsResponse = createdReturn.Items.Select(i =>
                {
                    var totalBeforeTaxItem = Math.Round(i.TotalPrice, 2);
                    var withholdingTaxAmount = Math.Round(totalBeforeTaxItem * (i.WithholdingTaxPercentage / 100m), 2);
                    var taxAmount = Math.Round(totalBeforeTaxItem * (i.TaxPercentage / 100m), 2);
                    var totalWithTax = Math.Round(totalBeforeTaxItem + taxAmount - withholdingTaxAmount, 2);

                    return new SalesReturnItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item?.Name ?? string.Empty,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        TotalBeforeTax = totalBeforeTaxItem,
                        TaxAmount = taxAmount,
                        WithholdingTaxAmount = withholdingTaxAmount,
                        TotalWithTax = totalWithTax,
                        TaxPercentage = i.TaxPercentage,
                        WithholdingTaxPercentage = i.WithholdingTaxPercentage
                    };
                }).ToList();

                var response = new SalesReturnResponse
                {
                    Id = createdReturn.Id,
                    ReturnNumber = createdReturn.ReturnNumber,
                    ReturnDate = createdReturn.Date,
                    CustomerId = createdReturn.CustomerId,
                    CustomerName = createdReturn.Customer?.Name ?? string.Empty,
                    InvoiceId = createdReturn.InvoiceId,
                    InvoiceNumber = createdReturn.Invoice?.InvoiceNumber ?? string.Empty,
                    Description = createdReturn.Description,
                    Items = itemsResponse,
                    TotalBeforeTax = totalBeforeTax,
                    TotalTaxAmount = totalTax,
                    TotalWithholdingTaxAmount = totalWithholding,
                    TotalAmount = totalAmount
                };

                _logger.LogInformation("تم إنشاء مرتجع المبيعات رقم {ReturnNumber} بنجاح", salesReturn.ReturnNumber);
                return ApiResponse<SalesReturnResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "فشل إنشاء المرتجع للفاتورة {InvoiceId}", request.InvoiceId);
                return ApiResponse<SalesReturnResponse>.Failure(new ErrorModel($"حدث خطأ أثناء إنشاء المرتجع: {ex.Message}", AppStatusCode.Failed));
            }
        }

        public async Task<ApiResponse<string>> UpdateAsync(int id, SalesReturnRequest request, CancellationToken cancellationToken = default)
        {

            var settingsResult = await _settingsService.GetAsync(cancellationToken);
            var salesReturnAccountId = settingsResult.Result?.SalesReturnAccountId;
            var costReturnedAccountId = settingsResult.Result?.COGSReturnAccountId;
            var vatRefundAccountId = settingsResult.Result?.VATReturnAccountId;

            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var existingReturn = await _unitOfWork.Repository<SalesReturns>()
                    .Query(x => x.Id == id)
                    .Include(x => x.Items)
                    .Include(x => x.Customer)
                    .Include(x => x.Invoice)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingReturn == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                var customer = await _unitOfWork.Repository<Customer>()
                    .GetByIdAsync(request.CustomerId, cancellationToken);
                if (customer == null)
                    return ApiResponse<string>.Failure(new ErrorModel("العميل غير موجود", AppStatusCode.NotFound));

                if (!customer.AccountId.HasValue || customer.AccountId.Value == 0)
                    return ApiResponse<string>.Failure(new ErrorModel("حساب العميل غير مرتبط", AppStatusCode.NotFound));

                var invoice = await _unitOfWork.Repository<Invoice>()
                    .Query(x => x.Id == request.InvoiceId && !x.IsDeleted)
                    .Include(x => x.Items)
                    .ThenInclude(i => i.Item)
                    .FirstOrDefaultAsync(cancellationToken);

                if (invoice == null)
                    return ApiResponse<string>.Failure(new ErrorModel("الفاتورة الأصلية غير موجودة", AppStatusCode.NotFound));

                foreach (var item in request.Items)
                {
                    var soldItem = invoice.Items.FirstOrDefault(x => x.ItemId == item.ItemId);
                    if (soldItem == null)
                        return ApiResponse<string>.Failure(new ErrorModel($"الصنف {item.ItemId} غير موجود في الفاتورة الأصلية", AppStatusCode.NotFound));

                    if (item.Quantity > soldItem.Quantity)
                        return ApiResponse<string>.Failure(new ErrorModel($"لا يمكن ارتجاع كمية أكبر من المباعة للصنف {item.ItemId}", AppStatusCode.NotFound));
                }

                existingReturn.Date = request.ReturnDate;
                existingReturn.CustomerId = request.CustomerId;
                existingReturn.InvoiceId = request.InvoiceId;
                existingReturn.Description = request.Description;

                _unitOfWork.Repository<ReturnItem>().RemoveRange(existingReturn.Items);

                existingReturn.Items = request.Items.Select(i =>
                {
                    var baseTotal = i.Quantity * i.UnitPrice;
                    return new ReturnItem
                    {
                        ItemId = i.ItemId,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        TotalPrice = baseTotal,
                        WithholdingTaxPercentage = i.WithholdingTaxPercentage,
                        TaxPercentage = i.TaxPercentage
                    };
                }).ToList();

                var totalBeforeTax = existingReturn.Items.Sum(x => x.TotalPrice);
                var totalTax = existingReturn.Items.Sum(x => Math.Round(x.TotalPrice * (x.TaxPercentage / 100m), 2));
                var totalWithholding = existingReturn.Items.Sum(x => Math.Round(x.TotalPrice * (x.WithholdingTaxPercentage / 100m), 2));
                var totalAmount = Math.Round(totalBeforeTax + totalTax - totalWithholding, 2);
                existingReturn.TotalAmount = totalAmount;

                _unitOfWork.Repository<SalesReturns>().Update(existingReturn);
                await _unitOfWork.CompleteAsync(cancellationToken);

                var salesReturnRestriction = await _unitOfWork.Repository<DailyRestriction>()
                    .Query(x => x.DocumentNumber == existingReturn.ReturnNumber &&
                               x.AccountingGuidance == AccountingGuidances.Accrual &&
                               x.Description.Contains("مرتجع مبيعات"))
                    .Include(x => x.Details)
                    .FirstOrDefaultAsync(cancellationToken);

                if (salesReturnRestriction != null)
                {
                    _unitOfWork.Repository<DailyRestrictionDetail>().RemoveRange(salesReturnRestriction.Details);

                    salesReturnRestriction.Details = new List<DailyRestrictionDetail>
            {
                new DailyRestrictionDetail
                {
                    AccountId = salesReturnAccountId,
                    CostCenterId = null,
                    Debit = totalBeforeTax,
                    Credit = 0,
                    Note = $"مدين: مردودات مبيعات عن مرتجع رقم {existingReturn.ReturnNumber} للعميل {customer.Name} بقيمة {totalBeforeTax:N2}",
                    From = customer.Name,
                    To = "مردودات المبيعات"
                },
                new DailyRestrictionDetail
                {
                    AccountId = vatRefundAccountId,
                    CostCenterId = null,
                    Debit = totalTax,
                    Credit = 0,
                    Note = $"مدين: ضريبة مستردة عن مرتجع مبيعات رقم {existingReturn.ReturnNumber} بقيمة {totalTax:N2}",
                    From = customer.Name,
                    To = "الضريبة المستردة"
                },
                new DailyRestrictionDetail
                {
                    AccountId = customer.AccountId.Value,
                    CostCenterId = null,
                    Debit = 0,
                    Credit = totalAmount,
                    Note = $"دائن: رصيد مستحق للعميل {customer.Name} عن مرتجع مبيعات رقم {existingReturn.ReturnNumber} بقيمة {totalAmount:N2}",
                    From = "مردودات المبيعات",
                    To = customer.Name
                }
            };

                    salesReturnRestriction.RestrictionDate = DateTime.Now;
                    salesReturnRestriction.Description = $"مرتجع مبيعات رقم {existingReturn.ReturnNumber} للعميل {customer.Name} (تم التعديل)";

                    _unitOfWork.Repository<DailyRestriction>().Update(salesReturnRestriction);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                var receiptPermission = await _unitOfWork.Repository<ReceiptPermission>()
                    .Query(x => x.DocumentNumber == existingReturn.ReturnNumber &&
                               x.Type == ReceiptType.SalesReturn)
                    .Include(x => x.Items)
                    .FirstOrDefaultAsync(cancellationToken);

                decimal totalCost = 0m;

                if (receiptPermission != null)
                {
                    _unitOfWork.Repository<ReceiptPermissionItem>().RemoveRange(receiptPermission.Items);

                    var newReceiptItems = new List<ReceiptPermissionItem>();
                    foreach (var rItem in existingReturn.Items)
                    {
                        var soldItem = invoice.Items.First(x => x.ItemId == rItem.ItemId);
                        var itemEntity = await _unitOfWork.Repository<Item>().GetByIdAsync(rItem.ItemId, cancellationToken);
                        decimal itemCost = itemEntity?.AverageCost ?? 0;

                        if (itemCost == 0)
                        {
                            itemCost = soldItem.UnitPrice;
                        }

                        totalCost += rItem.Quantity * itemCost;

                        newReceiptItems.Add(new ReceiptPermissionItem
                        {
                            ItemId = rItem.ItemId,
                            Quantity = rItem.Quantity,
                            UnitPrice = itemCost
                        });
                    }

                    receiptPermission.Items = newReceiptItems;
                    receiptPermission.PermissionDate = DateTime.Now;
                    receiptPermission.Notes = $"إذن استلام ناتج عن مرتجع مبيعات رقم {existingReturn.ReturnNumber} (تم التعديل)";
                    receiptPermission.TargetId = invoice.CustomerId;
                    receiptPermission.StoreId = invoice.StoreId;

                    _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);
                    await _unitOfWork.CompleteAsync(cancellationToken);
                }

                if (receiptPermission != null && totalCost > 0)
                {
                    var receiptRestriction = await _unitOfWork.Repository<DailyRestriction>()
                        .Query(x => x.DocumentNumber == existingReturn.ReturnNumber &&
                                   x.AccountingGuidance == AccountingGuidances.Stores &&
                                   x.Description.Contains("إذن استلام"))
                        .Include(x => x.Details)
                        .FirstOrDefaultAsync(cancellationToken);

                    if (receiptRestriction != null)
                    {
                        var storeEntity = await _unitOfWork.Repository<Store>().GetByIdAsync(invoice.StoreId, cancellationToken);
                        if (storeEntity == null)
                            throw new Exception($"المخزن {invoice.StoreId} غير موجود");

                        var storeAccountId = storeEntity.AccountId;
                        if (storeAccountId == 0)
                            throw new Exception($"حساب المخزون غير موجود للمخزن {invoice.StoreId}");

                        _unitOfWork.Repository<DailyRestrictionDetail>().RemoveRange(receiptRestriction.Details);

                        receiptRestriction.Details = new List<DailyRestrictionDetail>
                {
                    new DailyRestrictionDetail
                    {
                        AccountId = storeAccountId,
                        CostCenterId = null,
                        Debit = Math.Round(totalCost, 2),
                        Credit = 0,
                        Note = $"مدين: زيادة مخزون ناتج عن مرتجع مبيعات رقم {existingReturn.ReturnNumber} بقيمة {totalCost:N2}",
                        From = "تكلفة البضاعة المرتجعة",
                        To = storeEntity.Name
                    },
                    new DailyRestrictionDetail
                    {
                        AccountId = costReturnedAccountId,
                        CostCenterId = null,
                        Debit = 0,
                        Credit = Math.Round(totalCost, 2),
                        Note = $"دائن: تكلفة البضاعة المرتجعة لمرتجع مبيعات رقم {existingReturn.ReturnNumber} بقيمة {totalCost:N2}",
                        From = storeEntity.Name,
                        To = "تكلفة البضاعة المرتجعة"
                    }
                };

                        receiptRestriction.RestrictionDate = DateTime.Now;
                        receiptRestriction.Description = $"قيد إذن استلام مرتجع مبيعات رقم {existingReturn.ReturnNumber} (تم التعديل)";

                        _unitOfWork.Repository<DailyRestriction>().Update(receiptRestriction);
                        await _unitOfWork.CompleteAsync(cancellationToken);
                    }
                }

                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                _logger.LogInformation("تم تعديل مرتجع المبيعات رقم {ReturnNumber} بنجاح", existingReturn.ReturnNumber);
                return ApiResponse<string>.Success(AppErrors.UpdateSuccess, existingReturn.ReturnNumber);
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "فشل تعديل المرتجع {Id}", id);
                return ApiResponse<string>.Failure(new ErrorModel($"حدث خطأ أثناء تعديل المرتجع: {ex.Message}", AppStatusCode.Failed));
            }
        }

        public async Task<ApiResponse<string>> DeleteAsync(int id, CancellationToken cancellationToken = default)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync(cancellationToken);

                var existingReturn = await _unitOfWork.Repository<SalesReturns>()
                    .Query(x => x.Id == id)
                    .Include(x => x.Invoice)
                    .Include(x => x.Items)
                    .Include(x => x.Customer)
                    .FirstOrDefaultAsync(cancellationToken);

                if (existingReturn == null)
                    return ApiResponse<string>.Failure(AppErrors.NotFound);

                existingReturn.IsDeleted = !existingReturn.IsDeleted;
                _unitOfWork.Repository<SalesReturns>().Update(existingReturn);

                if (existingReturn.Invoice != null)
                {
                    existingReturn.Invoice.HasReturns = !existingReturn.IsDeleted;
                    existingReturn.Invoice.ReturnId = existingReturn.IsDeleted ? null : existingReturn.Id;
                    _unitOfWork.Repository<Invoice>().Update(existingReturn.Invoice);
                }

                var receiptPermission = await _unitOfWork.Repository<ReceiptPermission>()
                    .Query(x => x.DocumentNumber == existingReturn.ReturnNumber)
                    .Include(x => x.Items)
                    .FirstOrDefaultAsync(cancellationToken);

                if (receiptPermission != null)
                {
                    receiptPermission.IsDeleted = existingReturn.IsDeleted;
                    _unitOfWork.Repository<ReceiptPermission>().Update(receiptPermission);

                    var batches = await _unitOfWork.Repository<ItemBatch>()
                        .Query(x => x.ReceiptPermissionId == receiptPermission.Id)
                        .ToListAsync(cancellationToken);

                    foreach (var batch in batches)
                    {
                        batch.IsDeleted = existingReturn.IsDeleted;
                        _unitOfWork.Repository<ItemBatch>().Update(batch);
                    }

                    foreach (var item in receiptPermission.Items)
                    {
                        var itemEntity = await _unitOfWork.Repository<Item>().GetByIdAsync(item.ItemId, cancellationToken);
                        if (itemEntity != null)
                        {
                            if (existingReturn.IsDeleted)
                            {
                                itemEntity.CurrentBalance = Math.Max(0, itemEntity.CurrentBalance - (long)item.Quantity);
                            }
                            else
                            {
                                itemEntity.CurrentBalance += (long)item.Quantity;
                            }
                            _unitOfWork.Repository<Item>().Update(itemEntity);
                        }
                    }
                }

                var restrictions = await _unitOfWork.Repository<DailyRestriction>()
                    .Query(x => x.DocumentNumber == existingReturn.ReturnNumber)
                    .Include(x => x.Details)
                    .ToListAsync(cancellationToken);

                foreach (var restriction in restrictions)
                {
                    restriction.IsDeleted = existingReturn.IsDeleted;
                    _unitOfWork.Repository<DailyRestriction>().Update(restriction);
                }

                await _unitOfWork.CompleteAsync(cancellationToken);
                await _unitOfWork.CommitTransactionAsync(cancellationToken);

                var action = existingReturn.IsDeleted ? "تم حذف" : "تم استعادة";
                var message = $"{action} مرتجع المبيعات رقم {existingReturn.ReturnNumber} بنجاح";

                _logger.LogInformation("{Action} مرتجع المبيعات رقم {ReturnNumber}", action, existingReturn.ReturnNumber);

                return ApiResponse<string>.Success(
                    new ErrorModel(message, AppStatusCode.Success),
                    existingReturn.ReturnNumber
                );
            }
            catch (Exception ex)
            {
                await _unitOfWork.RollbackTransactionAsync(cancellationToken);
                _logger.LogError(ex, "فشل تبديل حالة الحذف للمرتجع {Id}", id);
                return ApiResponse<string>.Failure(new ErrorModel($"حدث خطأ أثناء تبديل حالة الحذف: {ex.Message}", AppStatusCode.Failed));
            }
        }

        public async Task<ApiResponse<PagedResponse<SalesReturnResponse>>> GetAllAsync(SearchRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var spec = new SalesReturnSpecification(request);
                var countSpec = new SalesReturnSpecification(request);
                countSpec.DisablePagination();

                var totalCount = await _unitOfWork.Repository<SalesReturns>()
                    .CountBySpecAsync(countSpec, cancellationToken);

                var returns = await _unitOfWork.Repository<SalesReturns>()
                    .ListAsync(spec, cancellationToken);

                var data = returns.Select(r =>
                {
                    var totalBeforeTax = r.Items.Sum(i => i.Quantity * i.UnitPrice);
                    var totalTax = r.Items.Sum(i => Math.Round((i.Quantity * i.UnitPrice) * (i.TaxPercentage / 100m), 2));
                    var totalWithholding = r.Items.Sum(i => Math.Round((i.Quantity * i.UnitPrice) * (i.WithholdingTaxPercentage / 100m), 2));
                    var totalAmount = Math.Round(totalBeforeTax - totalWithholding + totalTax, 2);

                    return new SalesReturnResponse
                    {
                        Id = r.Id,
                        ReturnNumber = r.ReturnNumber,
                        ReturnDate = r.Date,
                        CustomerId = r.CustomerId,
                        CustomerName = r.Customer?.Name ?? string.Empty,
                        InvoiceId = r.InvoiceId,
                        InvoiceNumber = r.Invoice?.InvoiceNumber ?? string.Empty,
                        IsDeleted = r.IsDeleted,
                        Description = r.Description,
                        TotalBeforeTax = totalBeforeTax,
                        TotalTaxAmount = totalTax,
                        TotalWithholdingTaxAmount = totalWithholding,
                        TotalAmount = totalAmount
                    };
                }).ToList();

                var pagedResponse = new PagedResponse<SalesReturnResponse>(data, totalCount, request.PageNumber, request.PageSize);
                return ApiResponse<PagedResponse<SalesReturnResponse>>.Success(AppErrors.Success, pagedResponse);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Sales Returns");
                return ApiResponse<PagedResponse<SalesReturnResponse>>.Failure(AppErrors.TransactionFailed);
            }
        }

        public async Task<ApiResponse<SalesReturnResponse>> GetByIdAsync(int id, CancellationToken cancellationToken)
        {
            try
            {
                var salesReturn = await _unitOfWork.Repository<SalesReturns>()
                    .Query()
                    .Where(r => r.Id == id)
                    .Include(r => r.Customer)
                    .Include(r => r.Invoice)
                    .Include(r => r.Items)
                        .ThenInclude(i => i.Item)
                    .FirstOrDefaultAsync(cancellationToken);

                if (salesReturn == null)
                    return ApiResponse<SalesReturnResponse>.Failure(AppErrors.NotFound);

                var response = new SalesReturnResponse
                {
                    Id = salesReturn.Id,
                    ReturnNumber = salesReturn.ReturnNumber,
                    ReturnDate = salesReturn.Date,
                    CustomerId = salesReturn.CustomerId,
                    CustomerName = salesReturn.Customer?.Name ?? string.Empty,
                    InvoiceId = salesReturn.InvoiceId,
                    InvoiceNumber = salesReturn.Invoice?.InvoiceNumber ?? string.Empty,
                    IsDeleted = salesReturn.IsDeleted,
                    Description = salesReturn.Description
                };

                response.Items = salesReturn.Items.Select(i =>
                {
                    var totalBeforeTax = Math.Round(i.Quantity * i.UnitPrice, 2);
                    var taxAmount = Math.Round(totalBeforeTax * (i.TaxPercentage / 100m), 2);
                    var withholdingTaxAmount = Math.Round(totalBeforeTax * (i.WithholdingTaxPercentage / 100m), 2);
                    var totalWithTax = Math.Round(totalBeforeTax - withholdingTaxAmount + taxAmount, 2);

                    return new SalesReturnItemResponse
                    {
                        ItemId = i.ItemId,
                        ItemName = i.Item?.Name ?? string.Empty,
                        Quantity = i.Quantity,
                        UnitPrice = i.UnitPrice,
                        TotalBeforeTax = totalBeforeTax,
                        TaxPercentage = i.TaxPercentage,
                        WithholdingTaxPercentage = i.WithholdingTaxPercentage,
                        TaxAmount = taxAmount,
                        WithholdingTaxAmount = withholdingTaxAmount,
                        TotalWithTax = totalWithTax
                    };
                }).ToList();
                response.TotalBeforeTax = response.Items.Sum(x => x.TotalBeforeTax);
                response.TotalTaxAmount = response.Items.Sum(x => x.TaxAmount);
                response.TotalWithholdingTaxAmount = response.Items.Sum(x => x.WithholdingTaxAmount);
                response.TotalAmount = response.Items.Sum(x => x.TotalWithTax);

                return ApiResponse<SalesReturnResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error fetching Sales Return by Id {Id}", id);
                return ApiResponse<SalesReturnResponse>.Failure(AppErrors.TransactionFailed);
            }
        }



        private async Task<string> GenerateReturnNumber(CancellationToken cancellationToken)
        {
            var year = DateTime.Now.Year;
            var count = await _unitOfWork.Repository<SalesReturns>()
                .CountAsync(x => x.Date.Year == year, cancellationToken);

            return $"SR-{year}-{(count + 1):D5}";
        }
    }
}
