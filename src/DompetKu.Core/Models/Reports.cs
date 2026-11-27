namespace DompetKu.Core.Models;

public sealed record MonthlySummary(decimal TotalIncome, decimal TotalExpense)
{
    public decimal Balance => TotalIncome - TotalExpense;
}

public sealed record CategoryTotal(string Category, decimal Total, decimal Percentage);
