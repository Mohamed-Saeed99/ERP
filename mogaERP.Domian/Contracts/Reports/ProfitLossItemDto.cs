using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace mogaERP.Domain.Contracts.Reports;

public class ProfitLossItemDto
{
    public string AccountName { get; set; } = string.Empty;
    public DateTime? Date { get; set; }
    public decimal Amount { get; set; }
    public string? Notes { get; set; }
}
public class ProfitLossReportDto
{
    public List<SummaryItemDto> Revenues { get; set; } = new();
    public List<SummaryItemDto> Expenses { get; set; } = new();
    public decimal CostOfGoodsSold { get; set; }
    public decimal TotalRevenues => Revenues?.Sum(x => x.TotalAmount) ?? 0m;
    public decimal TotalExpenses => Expenses?.Sum(x => x.TotalAmount) ?? 0m;
    public decimal GrossProfit => TotalRevenues - CostOfGoodsSold;
    public decimal NetProfit => GrossProfit - TotalExpenses;
    public List<ProfitLossItemDto> RevenuesDetails { get; set; } = new();
    public List<ProfitLossItemDto> ExpensesDetails { get; set; } = new();
    public decimal CostOfGoodsSoldReturns { get; set; }

}
public class SummaryItemDto
{
    public string AccountName { get; set; } = "";
    public decimal TotalAmount { get; set; }
}