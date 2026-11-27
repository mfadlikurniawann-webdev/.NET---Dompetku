using DompetKu.Core.Models;

namespace DompetKu.Core.Tests;

internal static class TestData
{
    public static Transaction Tx(
        TransactionType type, string category, decimal amount, DateOnly? date = null, string description = "test") => new()
    {
        Description = description,
        Amount = amount,
        Type = type,
        Category = category,
        Date = date ?? new DateOnly(2026, 11, 1)
    };

    public static Transaction Expense(string category, decimal amount, DateOnly? date = null, string description = "test") =>
        Tx(TransactionType.Expense, category, amount, date, description);

    public static Transaction Income(decimal amount, DateOnly? date = null, string description = "test") =>
        Tx(TransactionType.Income, "Gaji", amount, date, description);
}
