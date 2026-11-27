using DompetKu.Core.Infrastructure;
using DompetKu.Core.Models;
using DompetKu.Core.Services;
using static DompetKu.Core.Tests.TestData;

namespace DompetKu.Core.Tests;

public class BudgetServiceTests
{
    private readonly InMemoryBudgetRepository _repository = new();
    private readonly BudgetService _service;

    public BudgetServiceTests() => _service = new BudgetService(_repository);

    [Fact]
    public async Task SetAsync_SavesAndOverwritesLimit()
    {
        await _service.SetAsync("Makanan", 500_000);
        await _service.SetAsync("Makanan", 750_000);

        var budgets = await _service.GetAllAsync();
        Assert.Equal(750_000m, Assert.Single(budgets).Value);
    }

    [Fact]
    public async Task SetAsync_Zero_RemovesBudget()
    {
        await _service.SetAsync("Makanan", 500_000);
        await _service.SetAsync("Makanan", 0);

        Assert.Empty(await _service.GetAllAsync());
    }

    [Theory]
    [InlineData("Gaji", 1_000)]      // kategori pemasukan
    [InlineData("TidakAda", 1_000)]
    [InlineData("Makanan", -1)]
    public async Task SetAsync_InvalidInput_Throws(string category, decimal limit) =>
        await Assert.ThrowsAsync<ArgumentException>(() => _service.SetAsync(category, limit));

    [Fact]
    public void Evaluate_ComputesSpentPercentAndLevel_MostCriticalFirst()
    {
        var month = new[]
        {
            Expense("Makanan", 450),
            Expense("Makanan", 100),
            Expense("Hiburan", 85),
            Expense("Tagihan", 10),
            Income(9_999)
        };
        var budgets = new Dictionary<string, decimal> { ["Makanan"] = 500, ["Hiburan"] = 100, ["Tagihan"] = 1_000, ["Belanja"] = 200 };

        var result = BudgetService.Evaluate(month, budgets);

        Assert.Collection(result,
            s => { Assert.Equal("Makanan", s.Category); Assert.Equal(550m, s.Spent); Assert.Equal(110m, s.Percent); Assert.Equal(-50m, s.Remaining); Assert.Equal(BudgetLevel.Over, s.Level); },
            s => { Assert.Equal("Hiburan", s.Category); Assert.Equal(BudgetLevel.Warning, s.Level); },
            s => { Assert.Equal("Tagihan", s.Category); Assert.Equal(1m, s.Percent); Assert.Equal(BudgetLevel.Safe, s.Level); },
            s => { Assert.Equal("Belanja", s.Category); Assert.Equal(0m, s.Spent); });
    }

    [Theory]
    [InlineData(79.9, BudgetLevel.Safe)]
    [InlineData(80, BudgetLevel.Warning)]
    [InlineData(100, BudgetLevel.Warning)]   // pas habis = belum melebihi
    [InlineData(100.1, BudgetLevel.Over)]
    public void BudgetStatus_Level_UsesThresholds(decimal spent, BudgetLevel expected) =>
        Assert.Equal(expected, new BudgetStatus("Makanan", 100, spent).Level);
}
