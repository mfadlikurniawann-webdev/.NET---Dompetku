namespace DompetKu.Core.Models;

public sealed record MonthlySummary(decimal TotalIncome, decimal TotalExpense)
{
    public decimal Balance => TotalIncome - TotalExpense;
}

public sealed record CategoryTotal(string Category, decimal Total, decimal Percentage);

/// <summary>Total pemasukan & pengeluaran dalam satu bulan (untuk grafik tren).</summary>
public sealed record MonthlyPoint(int Year, int Month, decimal Income, decimal Expense)
{
    public decimal Balance => Income - Expense;
}

/// <summary>Kriteria pencarian di halaman transaksi. Nilai null = tidak difilter.</summary>
public sealed record TransactionFilter(string? Search = null, TransactionType? Type = null, string? Category = null);

public enum BudgetLevel
{
    Safe,
    Warning,
    Over
}

/// <summary>Pemakaian anggaran satu kategori dalam satu bulan.</summary>
public sealed record BudgetStatus(string Category, decimal Limit, decimal Spent)
{
    public const decimal WarningPercent = 80;

    public decimal Remaining => Limit - Spent;
    public decimal Percent => Limit == 0 ? 0 : Math.Round(Spent / Limit * 100, 1);

    public BudgetLevel Level => Percent switch
    {
        > 100 => BudgetLevel.Over,
        >= WarningPercent => BudgetLevel.Warning,
        _ => BudgetLevel.Safe
    };
}

/// <summary>Isi file backup (JSON) yang bisa dipulihkan kembali.</summary>
public sealed record BackupData(
    int Version,
    DateTimeOffset CreatedAt,
    IReadOnlyList<Transaction> Transactions,
    IReadOnlyDictionary<string, decimal> Budgets);
