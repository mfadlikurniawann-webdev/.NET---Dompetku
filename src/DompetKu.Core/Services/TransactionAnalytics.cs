using DompetKu.Core.Models;

namespace DompetKu.Core.Services;

/// <summary>Perhitungan laporan. Semua fungsi murni (pure function) sehingga mudah di-test.</summary>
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

    /// <summary>
    /// Untuk grafik bagian-dari-keseluruhan: maksimal <paramref name="maxParts"/> bagian.
    /// Kategori kecil di luar itu digabung ke "Lainnya".
    /// </summary>
    public static IReadOnlyList<CategoryTotal> TopCategories(IReadOnlyList<CategoryTotal> totals, int maxParts)
    {
        if (maxParts < 2) throw new ArgumentOutOfRangeException(nameof(maxParts));
        if (totals.Count <= maxParts) return totals;

        var keep = totals.Where(c => c.Category != "Lainnya").Take(maxParts - 1).ToList();
        var rest = totals.Except(keep).ToList();
        keep.Add(new CategoryTotal("Lainnya", rest.Sum(c => c.Total), rest.Sum(c => c.Percentage)));
        return keep;
    }

    public static IReadOnlyList<Transaction> Filter(IEnumerable<Transaction> transactions, TransactionFilter filter)
    {
        var query = transactions;

        if (!string.IsNullOrWhiteSpace(filter.Search))
        {
            var term = filter.Search.Trim();
            query = query.Where(t =>
                t.Description.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                t.Category.Contains(term, StringComparison.OrdinalIgnoreCase));
        }
        if (filter.Type is { } type)
            query = query.Where(t => t.Type == type);
        if (!string.IsNullOrEmpty(filter.Category))
            query = query.Where(t => t.Category == filter.Category);

        return query.OrderByDescending(t => t.Date).ThenBy(t => t.Description).ToList();
    }

    /// <summary>Pemasukan & pengeluaran untuk <paramref name="months"/> bulan terakhir, berakhir di <paramref name="endMonth"/>.</summary>
    public static IReadOnlyList<MonthlyPoint> MonthlyTrend(IEnumerable<Transaction> transactions, DateOnly endMonth, int months)
    {
        if (months < 1) throw new ArgumentOutOfRangeException(nameof(months));

        var start = new DateOnly(endMonth.Year, endMonth.Month, 1).AddMonths(-(months - 1));
        var income = new decimal[months];
        var expense = new decimal[months];

        foreach (var t in transactions)
        {
            var index = (t.Date.Year - start.Year) * 12 + (t.Date.Month - start.Month);
            if (index < 0 || index >= months) continue;
            if (t.Type == TransactionType.Income) income[index] += t.Amount;
            else expense[index] += t.Amount;
        }

        return Enumerable.Range(0, months)
            .Select(i =>
            {
                var month = start.AddMonths(i);
                return new MonthlyPoint(month.Year, month.Month, income[i], expense[i]);
            })
            .ToList();
    }

    /// <summary>Persentase perubahan. <c>null</c> jika pembanding 0 (tidak bisa dihitung).</summary>
    public static decimal? PercentChange(decimal current, decimal previous) =>
        previous == 0 ? null : Math.Round((current - previous) / previous * 100, 1);

    /// <summary>Berapa persen pemasukan yang tersisa (ditabung). <c>null</c> jika tidak ada pemasukan.</summary>
    public static decimal? SavingsRate(MonthlySummary summary) =>
        summary.TotalIncome == 0 ? null : Math.Round(summary.Balance / summary.TotalIncome * 100, 1);
}
