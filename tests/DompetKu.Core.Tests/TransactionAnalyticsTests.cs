using DompetKu.Core.Models;
using DompetKu.Core.Services;

namespace DompetKu.Core.Tests;

public class TransactionAnalyticsTests
{
    private static Transaction Make(TransactionType type, string category, decimal amount) => new()
    {
        Description = "test",
        Amount = amount,
        Type = type,
        Category = category,
        Date = new DateOnly(2026, 11, 1)
    };

    [Fact]
    public void Summarize_CalculatesIncomeExpenseAndBalance()
    {
        var summary = TransactionAnalytics.Summarize(
        [
            Make(TransactionType.Income, "Gaji", 5_000_000),
            Make(TransactionType.Expense, "Makanan", 1_200_000),
            Make(TransactionType.Expense, "Tagihan", 800_000)
        ]);

        Assert.Equal(5_000_000m, summary.TotalIncome);
        Assert.Equal(2_000_000m, summary.TotalExpense);
        Assert.Equal(3_000_000m, summary.Balance);
    }

    [Fact]
    public void Summarize_Empty_ReturnsZeros()
    {
        var summary = TransactionAnalytics.Summarize([]);

        Assert.Equal(0m, summary.Balance);
    }

    [Fact]
    public void ExpenseByCategory_GroupsSortsAndCalculatesPercentage()
    {
        var result = TransactionAnalytics.ExpenseByCategory(
        [
            Make(TransactionType.Expense, "Makanan", 300),
            Make(TransactionType.Expense, "Tagihan", 500),
            Make(TransactionType.Expense, "Makanan", 200),
            Make(TransactionType.Income, "Gaji", 9_999) // pemasukan diabaikan
        ]);

        Assert.Collection(result,
            first =>
            {
                Assert.Equal("Makanan", first.Category);
                Assert.Equal(500m, first.Total);
                Assert.Equal(50m, first.Percentage);
            },
            second =>
            {
                Assert.Equal("Tagihan", second.Category);
                Assert.Equal(50m, second.Percentage);
            });
    }

    [Fact]
    public void DailyExpenses_SumsExpensesPerDay_IgnoresIncomeAndOtherMonths()
    {
        Transaction At(TransactionType type, int year, int month, int day, decimal amount) =>
            Make(type, type == TransactionType.Income ? "Gaji" : "Makanan", amount) with { Date = new DateOnly(year, month, day) };

        var result = TransactionAnalytics.DailyExpenses(
        [
            At(TransactionType.Expense, 2026, 2, 3, 100),
            At(TransactionType.Expense, 2026, 2, 3, 50),
            At(TransactionType.Expense, 2026, 2, 28, 70),
            At(TransactionType.Income, 2026, 2, 3, 9_999),   // pemasukan diabaikan
            At(TransactionType.Expense, 2026, 3, 3, 9_999)   // bulan lain diabaikan
        ], 2026, 2);

        Assert.Equal(28, result.Count); // Februari 2026 = 28 hari
        Assert.Equal(150m, result[2]);
        Assert.Equal(70m, result[27]);
        Assert.Equal(220m, result.Sum());
    }

    [Fact]
    public void ExpenseByCategory_NoExpenses_ReturnsEmpty()
    {
        var result = TransactionAnalytics.ExpenseByCategory([Make(TransactionType.Income, "Gaji", 100)]);

        Assert.Empty(result);
    }
}
