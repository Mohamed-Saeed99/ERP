using Microsoft.EntityFrameworkCore;
using mogaERP.Domain.Contracts.Dashboard;
using mogaERP.Domain.Contracts.Reports;
using mogaERP.Domain.Interfaces.AccountingModule;
using mogaERP.Domain.Interfaces.Dashboard;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace mogaERP.Services.Services.Dashboard
{
    public class DashboardService : IDashboardService
    {
        private readonly IUnitOfWork _unitOfWork;

        public DashboardService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // ========================= الإيرادات =========================
        public async Task<decimal> GetTotalRevenuesAsync(CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var revenueDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("3"))
                .Select(d => (d.Credit ?? 0m) - (d.Debit ?? 0m))
                .Where(amount => amount != 0);

            return revenueDetails.Sum();
        }


        // ========================= المصروفات =========================
        public async Task<decimal> GetTotalExpensesAsync(CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var expenseDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("4"))
                .Select(d => (d.Debit ?? 0m) - (d.Credit ?? 0m))
                .Where(amount => amount != 0);

            return expenseDetails.Sum();
        }



        //نسبة المصروفات من الايرادات
        public async Task<decimal> GetExpensesPercentageAsync(CancellationToken cancellationToken = default)
        {
            var totalRevenues = await GetTotalRevenuesAsync(cancellationToken);
            if (totalRevenues == 0) return 0;

            var totalExpenses = await GetTotalExpensesAsync(cancellationToken);
            return (totalExpenses / totalRevenues) * 100; 
        }

        // ========================= صافي الأرباح =========================
        public async Task<decimal> GetNetProfitAsync(CancellationToken cancellationToken = default)
        {
            var totalRevenues = await GetTotalRevenuesAsync(cancellationToken);
            var totalExpenses = await GetTotalExpensesAsync(cancellationToken);
            return totalRevenues - totalExpenses;
        }


        public async Task<MonthlyCashFlowDto> GetMonthlyCashFlowAsync(CancellationToken cancellationToken = default)
        {
            var year = DateTime.Now.Year;
            var months = Enumerable.Range(1, 12).ToList();

            var inflows = new List<decimal>();
            var outflows = new List<decimal>();
            var netFlows = new List<decimal>();

            foreach (var month in months)
            {
                var inflow = await GetCashInflowAsync(month, year, cancellationToken);
                var outflow = await GetCashOutflowAsync(month, year, cancellationToken);

                inflows.Add(inflow);
                outflows.Add(outflow);
                netFlows.Add(inflow - outflow);
            }

            return new MonthlyCashFlowDto
            {
                Months = months
                    .Select(m => new DateTime(year, m, 1)
                    .ToString("MMMM", new CultureInfo("ar")))
                    .ToList(),

                Incomes = inflows,      // Cash In
                Expenses = outflows,    // Cash Out
            };
        }


        public async Task<decimal> GetCashInflowAsync( int month, int year, CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d =>
                    !d.DailyRestriction.IsDeleted &&
                    d.Account.AccountNumber == "1020101" &&  // حساب النقدية
                    (d.Debit ?? 0) > 0 &&
                    d.DailyRestriction.RestrictionDate.HasValue &&
                    d.DailyRestriction.RestrictionDate.Value.Month == month &&
                    d.DailyRestriction.RestrictionDate.Value.Year == year
                )
                .SumAsync(d => d.Debit ?? 0, cancellationToken);
        }

        public async Task<decimal> GetCashOutflowAsync(int month,int year, CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d =>
                    !d.DailyRestriction.IsDeleted &&
                    d.Account.AccountNumber == "1020101" &&   // حساب النقدية
                    (d.Credit ?? 0) > 0 &&
                    d.DailyRestriction.RestrictionDate.HasValue &&
                    d.DailyRestriction.RestrictionDate.Value.Month == month &&
                    d.DailyRestriction.RestrictionDate.Value.Year == year
                )
                .SumAsync(d => d.Credit ?? 0, cancellationToken);
        }


        public async Task<decimal> GetTotalRevenuesByMonthAsync(int month, int year, CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted
                            && d.DailyRestriction.RestrictionDate.HasValue
                            && d.DailyRestriction.RestrictionDate.Value.Month == month
                            && d.DailyRestriction.RestrictionDate.Value.Year == year)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var revenueDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("3"))
                .Select(d => (d.Credit ?? 0m) - (d.Debit ?? 0m))
                .Where(amount => amount != 0);

            return revenueDetails.Sum();
        }

        public async Task<decimal> GetTotalExpensesByMonthAsync(int month, int year, CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted
                            && d.DailyRestriction.RestrictionDate.HasValue
                            && d.DailyRestriction.RestrictionDate.Value.Month == month
                            && d.DailyRestriction.RestrictionDate.Value.Year == year)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var expenseDetails = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("4"))
                .Select(d => Math.Abs((d.Debit ?? 0m) - (d.Credit ?? 0m)))
                .Where(amount => amount != 0);

            return expenseDetails.Sum();
        }


        public async Task<List<decimal>> GetMonthlyProfitGrowthAsync(CancellationToken cancellationToken = default)
        {
            var monthlyCashFlow = await GetMonthlyCashFlowAsync(cancellationToken);
            var profits = monthlyCashFlow.Incomes.Zip(monthlyCashFlow.Expenses, (inc, exp) => inc - exp).ToList();

            var growthRates = new List<decimal>();
            for (int i = 0; i < profits.Count; i++)
            {
                if (i == 0)
                    growthRates.Add(0);
                else
                {
                    var previous = profits[i - 1] != 0 ? profits[i - 1] : 1;
                    var growth = ((profits[i] - profits[i - 1]) / Math.Abs(previous)) * 100;
                    growthRates.Add(Math.Round(growth, 1));
                }
            }
            return growthRates;
        }


        // هامش الربح

        public async Task<decimal> GetTotalProfitMarginAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                var totalRevenue = await GetTotalRevenuesAsync(cancellationToken);
                var totalExpenses = await GetTotalExpensesAsync(cancellationToken);

                if (totalRevenue <= 0)
                    return 0m;

                var profit = totalRevenue - totalExpenses;
                var profitMargin = (profit / totalRevenue) * 100;

                return Math.Round(profitMargin, 2);
            }
            catch (Exception ex)
            {
                return 0m;
            }

        }
        // تفاصيل الربح 
        private async Task<decimal> GetExpenseValueByNameAsync(string accountName, CancellationToken cancellationToken)
        {
            var breakdown = await GetExpenseBreakdownAsync(cancellationToken);
            return breakdown.Result?.Categories
                .Zip(breakdown.Result.Values, (name, value) => new { name, value })
                .Where(x => x.name == accountName)
                .Select(x => x.value)
                .FirstOrDefault() ?? 0;
        }

        public async Task<NetProfitDetailsResponse> GetNetProfitDetailsAsync(CancellationToken cancellationToken = default)
        {
            var response = new NetProfitDetailsResponse();

            var revenueDetails = await GetRevenueDetailsAsync(cancellationToken);
            decimal totalRevenues = revenueDetails.TotalRevenue;
            response.Steps.Add(new NetProfitStep { Name = "الإيرادات", Value = totalRevenues });

            decimal costOfSales = await GetExpenseValueByNameAsync("تكلفة البضاعة المباعة", cancellationToken);
            decimal operationalExpenses =
                await GetExpenseValueByNameAsync("مصروف اجور", cancellationToken) +
                await GetExpenseValueByNameAsync("مصروفات تشغيلية متنوعة", cancellationToken) +
                await GetExpenseValueByNameAsync("مصروفات تشغيل لدى الغير", cancellationToken) +
                await GetExpenseValueByNameAsync("مصروفات نقل تشغيلية", cancellationToken) +
                await GetExpenseValueByNameAsync("مصروف كهرباء و ماء", cancellationToken) +
                await GetExpenseValueByNameAsync("مصروفات تأمينات إجتماعية", cancellationToken);

            decimal adminExpenses =
                await GetExpenseValueByNameAsync("مصروف أجور الإدارة", cancellationToken) +
                await GetExpenseValueByNameAsync("مصروف الأدوات المكتبية", cancellationToken) +
                await GetExpenseValueByNameAsync("مصروفات نثرية", cancellationToken) +
                await GetExpenseValueByNameAsync("مصروفات إدارية ومكتبية أخرى", cancellationToken);

            decimal marketingExpenses =
                await GetExpenseValueByNameAsync("عمولات المبيعات", cancellationToken) +
                await GetExpenseValueByNameAsync("مشتريات التعبئة والتغليف", cancellationToken) +
                await GetExpenseValueByNameAsync("مصروفات دعاية وتسويق أخرى", cancellationToken);

            decimal bankExpenses =
                await GetExpenseValueByNameAsync("مصروفات بنكية", cancellationToken) +
                await GetExpenseValueByNameAsync("عمولات بنكية", cancellationToken);

            decimal taxes = await GetExpenseValueByNameAsync("الضرائب", cancellationToken);

            decimal detailedExpenses = costOfSales + operationalExpenses + adminExpenses + marketingExpenses + bankExpenses + taxes;

            var totalExpenses = await GetTotalExpensesAsync(cancellationToken);
            decimal otherExpenses = totalExpenses - detailedExpenses; 

            if (costOfSales != 0) response.Steps.Add(new NetProfitStep { Name = "تكلفة المبيعات", Value = -costOfSales });
            if (operationalExpenses != 0) response.Steps.Add(new NetProfitStep { Name = "المصروفات التشغيلية", Value = -operationalExpenses });
            if (adminExpenses != 0) response.Steps.Add(new NetProfitStep { Name = "المصروفات الإدارية", Value = -adminExpenses });
            if (marketingExpenses != 0) response.Steps.Add(new NetProfitStep { Name = "المصروفات التسويقية", Value = -marketingExpenses });
            if (bankExpenses != 0) response.Steps.Add(new NetProfitStep { Name = "المصروفات البنكية", Value = -bankExpenses });
            if (taxes != 0) response.Steps.Add(new NetProfitStep { Name = "الضرائب", Value = -taxes });
            if (otherExpenses != 0) response.Steps.Add(new NetProfitStep { Name = "مصروفات أخرى", Value = -otherExpenses });

            response.NetProfit = totalRevenues - totalExpenses;

            return response;
        }







        // تفاصيل المصروفات 
        public async Task<ApiResponse<ExpenseBreakdownResponse>> GetExpenseBreakdownAsync(
    CancellationToken cancellationToken = default)
        {
            try
            {               
                var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                    .Query(x => x.Account.AccountNumber.StartsWith("4"))
                    .Include(x => x.Account)
                    .ToListAsync(cancellationToken);

                if (details.Count == 0)
                {
                    return ApiResponse<ExpenseBreakdownResponse>.Success(AppErrors.Success,
                        new ExpenseBreakdownResponse());
                }

                var grouped = details
                    .GroupBy(d => new { d.Account.Id, d.Account.AccountNumber, d.Account.NameAR })
                    .Select(g =>
                    {
                        decimal debit = g.Sum(x => x.Debit ?? 0);
                        decimal credit = g.Sum(x => x.Credit ?? 0);

                        decimal expense = debit - credit;
                        decimal positiveExpense = Math.Abs(expense);

                        return new ExpenseBreakdownItem
                        {
                            AccountName = g.Key.NameAR,
                            Value = positiveExpense
                        };
                    })
                    .Where(x => x.Value > 0)
                    .OrderByDescending(x => x.Value)
                    .ToList();

                var response = new ExpenseBreakdownResponse
                {
                    Categories = grouped.Select(x => x.AccountName).ToList(),
                    Values = grouped.Select(x => x.Value).ToList()
                };

                return ApiResponse<ExpenseBreakdownResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                return ApiResponse<ExpenseBreakdownResponse>.Failure(AppErrors.TransactionFailed);
            }
        }

        // تفاصيل الايرادات 
        public async Task<RevenueDetailsResponse> GetRevenueDetailsAsync(CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            // كل القيود اللي رقم الحساب يبدأ بـ 3
            var revenueSums = details
                .Where(d => d.Account != null && d.Account.AccountNumber.StartsWith("3"))
                .GroupBy(d => d.Account.AccountNumber)
                .Select(g => new RevenueAccountDetail
                {
                    AccountNumber = g.Key,
                    AccountName = g.First().Account.NameAR,
                    Total = g.Sum(d => (d.Credit ?? 0m) - (d.Debit ?? 0m))
                })
                .OrderBy(x => x.AccountNumber)
                .ToList();

            return new RevenueDetailsResponse
            {
                Accounts = revenueSums,
                TotalRevenue = revenueSums.Sum(x => x.Total) // هيتطابق مع GetTotalRevenuesAsync
            };
        }



        // الذمم الدائنة و المدينة 

        public async Task<ApiResponse<ReceivablePayableResponse>> GetReceivablePayableAsync(CancellationToken cancellationToken = default)
        {
            try
            {
                
                var accounts = await _unitOfWork.Repository<AccountTree>()
                    .Query(a => a.AccountNumber.StartsWith("1") || a.AccountNumber.StartsWith("2")) 
                    .ToListAsync(cancellationToken);

                
                var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                    .Query()                   
                    .Include(x => x.Account)  
                    .ToListAsync(cancellationToken);


                var list = accounts.Select(acc =>
                {
                    var accDetails = details.Where(d => d.AccountId == acc.Id);
                    decimal debit = accDetails.Sum(d => d.Debit ?? 0);
                    decimal credit = accDetails.Sum(d => d.Credit ?? 0);

                    decimal balance = debit - credit;
                    return new ReceivablePayableItem
                    {
                        AccountNumber = acc.AccountNumber,
                        AccountName = acc.NameAR,
                        Balance = balance
                    };
                })
                .Where(x => x.Balance != 0)
                .OrderBy(x => x.AccountNumber)
                .ToList();

                var response = new ReceivablePayableResponse
                {
                    Items = list,
                    TotalReceivable = list.Where(a => a.Balance > 0).Sum(a => a.Balance),
                    TotalPayable = list.Where(a => a.Balance < 0).Sum(a => Math.Abs(a.Balance))
                };

                return ApiResponse<ReceivablePayableResponse>.Success(AppErrors.Success, response);
            }
            catch (Exception ex)
            {
                return ApiResponse<ReceivablePayableResponse>.Failure(AppErrors.TransactionFailed);
            }
        }



        // رصيد البنوك و المخازن 
        public async Task<decimal> GetCurrentCashBalanceAsync(CancellationToken cancellationToken = default)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted)
                .Include(d => d.Account)
                .Include(d => d.DailyRestriction)
                .ToListAsync(cancellationToken);

            var cashBalance = details
                .Where(d => d.Account != null &&
                            (d.Account.AccountNumber == "1020101" ||    
                             d.Account.AccountNumber.StartsWith("10202"))) 
                .Select(d => (d.Debit ?? 0m) - (d.Credit ?? 0m))
                .Sum();

            return cashBalance;
        }

        // ========================= الرصيد المتوقع للشهر القادم =========================
        public async Task<decimal> GetExpectedNextMonthBalanceAsync(CancellationToken cancellationToken = default)
        {

            decimal cashBalance = await GetAccountBalanceByNumberAsync("1020101", cancellationToken);


            decimal expectedClientPayments = await GetAccountBalanceByNumberAsync("1020301", cancellationToken);


            decimal expectedSupplierPayments = await GetAccountBalanceByNumberAsync("2010101", cancellationToken);


            decimal totalExpectedExpenses = await GetTotalExpensesAsync(cancellationToken);


            if (cashBalance < 1)
            {
                decimal expectedBalance = 0;
                return expectedBalance;
            }
            else
            {
                decimal expectedBalance =
                cashBalance
                + expectedClientPayments
                - expectedSupplierPayments
                - totalExpectedExpenses;
                return expectedBalance;
            }

        }

        // help get expected Balance
        private async Task<decimal> GetAccountBalanceByNumberAsync(string accountNumber, CancellationToken cancellationToken)
        {
            var details = await _unitOfWork.Repository<DailyRestrictionDetail>()
                .Query(d => !d.DailyRestriction.IsDeleted)
                .Include(d => d.Account)
                .ToListAsync(cancellationToken);

            return details
                .Where(d => d.Account != null && d.Account.AccountNumber == accountNumber)
                .Sum(d => (d.Debit ?? 0m) - (d.Credit ?? 0m));
        }



        //ManufacturingOrdersCount
        public async Task<int> GetManufacturingOrdersCountAsync(CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.Repository<ManufacturingOrder>()
                .CountAsync(m => !m.IsDeleted, cancellationToken);
        }

        //CustomerCount
        public async Task<int> GetCustomersCountAsync(CancellationToken cancellationToken = default)
        {
            return await _unitOfWork.Repository<Customer>()
                .CountAsync(c => !c.IsDeleted, cancellationToken);
        }

        // ==================== عدد العملاء لكل شهر ====================
        public async Task<List<int>> GetCustomersCountByMonthAsync(CancellationToken cancellationToken = default)
        {
            var currentYear = DateTime.Now.Year;
            var result = new List<int>();

            for (int month = 1; month <= 12; month++)
            {
                var count = await _unitOfWork.Repository<Customer>()
                    .CountAsync(c =>
                        !c.IsDeleted &&
                        c.CreatedOn.Year == currentYear &&
                        c.CreatedOn.Month == month,
                        cancellationToken);

                result.Add(count);
            }

            return result;
        }

        // ==================== معدل نمو العملاء الشهري ====================
        public async Task<List<decimal>> GetMonthlyCustomersGrowthAsync(CancellationToken cancellationToken = default)
        {
            var monthlyCounts = await GetCustomersCountByMonthAsync(cancellationToken);
            var growthRates = new List<decimal>();

            for (int i = 0; i < monthlyCounts.Count; i++)
            {
                if (i == 0)
                {
                    growthRates.Add(0); 
                }
                else
                {
                    var prev = monthlyCounts[i - 1];
                    decimal growth;

                    if (prev == 0)
                        growth = monthlyCounts[i]; 
                    else
                        growth = ((monthlyCounts[i] - prev) / (decimal)prev) * 100;

                    
                    if (growth < 0)
                        growth = 0;

                    growthRates.Add(Math.Round(growth, 1));
                }
            }

            return growthRates;
        }


        // best customers
        public async Task<List<TopCustomerDto>> GetTopCustomersAsync(int top = 5, CancellationToken cancellationToken = default)
        {
            var topCustomers = await _unitOfWork.Repository<Project>()
                .Query()
                .Where(p => p.Customer != null)
                .GroupBy(p => p.Customer!)
                .Select(g => new TopCustomerDto
                {
                    CustomerId = g.Key.Id,
                    CustomerName = g.Key.Name,
                    ProjectsCount = g.Count(),
                    TotalBudget = g.Sum(p => p.Budget)
                })
                .OrderByDescending(x => x.ProjectsCount)
                .Take(top)
                .ToListAsync(cancellationToken);

            return topCustomers;
        }


        public async Task<List<FinancialAlertDto>> GetFinancialAlertsAsync(CancellationToken cancellationToken = default)
        {
            var alerts = new List<FinancialAlertDto>();


            var expensePercentage = await GetExpensesPercentageAsync(cancellationToken);
            if (expensePercentage > 50) 
            {
                alerts.Add(new FinancialAlertDto
                {
                    Type = "danger",
                    Icon = "bi-graph-down-arrow",
                    Message = $"ارتفاع المصروفات التشغيلية بنسبة {Math.Round(expensePercentage, 1)}% مقارنة بالإيرادات."
                });
            }
            else if (expensePercentage > 30)
            {
                alerts.Add(new FinancialAlertDto
                {
                    Type = "warning",
                    Icon = "bi-exclamation-triangle-fill",
                    Message = $"المصروفات تشكل نسبة {Math.Round(expensePercentage, 1)}% من الإيرادات."
                });
            }

            var netProfit = await GetNetProfitAsync(cancellationToken);
            if (netProfit < 0)
            {
                alerts.Add(new FinancialAlertDto
                {
                    Type = "danger",
                    Icon = "bi-graph-down-arrow",
                    Message = $"تحقق الشركة خسارة بقيمة {netProfit:C0} هذا الشهر."
                });
            }
            else if (netProfit < 10000) 
            {
                alerts.Add(new FinancialAlertDto
                {
                    Type = "warning",
                    Icon = "bi-exclamation-triangle-fill",
                    Message = $"صافي الأرباح منخفض هذا الشهر: {netProfit:C0}."
                });
            }
            else
            {
                alerts.Add(new FinancialAlertDto
                {
                    Type = "success",
                    Icon = "bi-graph-up-arrow",
                    Message = $"صافي الأرباح لهذا الشهر: {netProfit:C0}."
                });
            }

            var cashBalance = await GetCurrentCashBalanceAsync(cancellationToken);
            if (cashBalance < 0)
            {
                alerts.Add(new FinancialAlertDto
                {
                    Type = "danger",
                    Icon = "bi-cash-coin",
                    Message = $"الرصيد النقدي الحالي سلبي: {cashBalance:C0}."
                });
            }
            else
            {
                alerts.Add(new FinancialAlertDto
                {
                    Type = "info",
                    Icon = "bi-cash-coin",
                    Message = $"الرصيد النقدي الحالي: {cashBalance:C0}."
                });
            }

            return alerts;
        }


    }
}
