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

    /// <summary>Total pengeluaran per tanggal dalam satu bulan (indeks 0 = tanggal 1).</summary>
    public static IReadOnlyList<decimal> DailyExpenses(IEnumerable<Transaction> transactions, int year, int month)
    {
        var days = new decimal[DateTime.DaysInMonth(year, month)];
        foreach (var t in transactions)
        {
            if (t.Type == TransactionType.Expense && t.Date.Year == year && t.Date.Month == month)
                days[t.Date.Day - 1] += t.Amount;
        }
        return days;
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
