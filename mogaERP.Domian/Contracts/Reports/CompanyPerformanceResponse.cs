namespace mogaERP.Domain.Contracts.Reports;
//public class CompanyPerformanceResponse
//{
//    // Monthly breakdown keyed by "YYYY-MM"
//    public Dictionary<string, decimal> MonthlyRevenue { get; set; } = new();
//    public Dictionary<string, decimal> MonthlyExpenses { get; set; } = new();
//    public Dictionary<string, decimal> MonthlyProfit { get; set; } = new();

//    // Aggregate metrics
//    public decimal RevenueTrend { get; set; } // percent
//    public decimal ExpenseTrend { get; set; } // percent
//    public decimal ProfitMargin { get; set; } // percent
//    public decimal CashFlowEfficiency { get; set; } // percent of revenue
//    public decimal OperatingEfficiency { get; set; } // percent
//    public decimal AssetUtilization { get; set; } // percent

//    // Human-readable insights
//    public List<string> PerformanceInsights { get; set; } = new();
//}

public class CompanyPerformanceResponse
{
    public Dictionary<string, decimal> MonthlyRevenue { get; set; } = new();
    public Dictionary<string, decimal> MonthlyExpenses { get; set; } = new();
    public Dictionary<string, decimal> MonthlyProfit { get; set; } = new();

    public FinancialSummaryDto FinancialSummary { get; set; }
    public FinancialRatiosDto FinancialRatios { get; set; }
    public List<RevenueExpenseDto> RevenueExpensesAnalysis { get; set; }
    public CashFlowSummaryDto CashFlowSummary { get; set; }
    public OperationalIndicatorsDto OperationalIndicators { get; set; }
    public List<string> PerformanceInsights { get; set; } = new();
}

public class MonthlyRevenueExpense
{
    public decimal Revenue { get; set; }
    public decimal Expenses { get; set; }
}

public class FinancialSummaryDto
{
    public string Period { get; set; }
    public decimal TotalRevenue { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit { get; set; }
    public decimal NetProfitMargin { get; set; }
}

public class FinancialRatiosDto
{
    public decimal GrossMargin { get; set; }
    public decimal NetProfitMargin { get; set; }
    public decimal ROI { get; set; }
    public decimal CurrentRatio { get; set; }
    public decimal CashFlowEfficiency { get; set; }
}

public class RevenueExpenseDto
{
    public string Month { get; set; }
    public decimal Revenue { get; set; }
    public decimal Expenses { get; set; }
    public decimal Profit { get; set; }
}

public class CashFlowSummaryDto
{
    public decimal Operating { get; set; }
    public decimal Investing { get; set; }
    public decimal Financing { get; set; }
    public decimal NetCashFlow { get; set; }
}

public class OperationalIndicatorsDto
{
    public decimal InventoryTurnover { get; set; }
    public decimal CollectionRate { get; set; }
    public decimal ExpenseToRevenueRatio { get; set; }
}
