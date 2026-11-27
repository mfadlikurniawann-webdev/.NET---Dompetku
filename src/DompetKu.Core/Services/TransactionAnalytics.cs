using DompetKu.Core.Models;

namespace DompetKu.Core.Services;

/// <summary>Perhitungan laporan. Fungsi murni (pure function) sehingga mudah di-test.</summary>
public static class TransactionAnalytics
{
    public static MonthlySummary Summarize(IEnumerable<Transaction> transactions)
    {
        decimal income = 0, expense = 0;
        foreach (var t in transactions)
        {
            if (t.Type == TransactionType.Income) income += t.Amount;
            else expense += t.Amount;
        }
        return new MonthlySummary(income, expense);
    }

    public static IReadOnlyList<CategoryTotal> ExpenseByCategory(IEnumerable<Transaction> transactions)
    {
        var groups = transactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category)
            .Select(g => new { Category = g.Key, Total = g.Sum(t => t.Amount) })
            .ToList();

        var grandTotal = groups.Sum(g => g.Total);
        if (grandTotal == 0) return [];

        return groups
            .Select(g => new CategoryTotal(g.Category, g.Total, Math.Round(g.Total / grandTotal * 100, 1)))
            .OrderByDescending(c => c.Total)
            .ThenBy(c => c.Category)
            .ToList();
    }
}
