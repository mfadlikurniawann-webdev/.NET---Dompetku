using DompetKu.Core.Models;
using DompetKu.Core.Services;
using static DompetKu.Core.Tests.TestData;

namespace DompetKu.Core.Tests;

/// <summary>Filter, tren bulanan, perbandingan, dan kategori teratas.</summary>
public class ReportingTests
{
    [Fact]
    public void Filter_BySearchText_MatchesDescriptionOrCategory_CaseInsensitive()
    {
        var items = new[]
        {
            Expense("Makanan", 1, description: "Kopi susu"),
            Expense("Transportasi", 1, description: "Ojek"),
            Expense("Hiburan", 1, description: "Nonton")
        };

        var result = TransactionAnalytics.Filter(items, new TransactionFilter(Search: "  KOPI "));
        var byCategory = TransactionAnalytics.Filter(items, new TransactionFilter(Search: "transport"));

        Assert.Equal("Kopi susu", Assert.Single(result).Description);
        Assert.Equal("Ojek", Assert.Single(byCategory).Description);
    }

    [Fact]
    public void Filter_ByTypeAndCategory_CombinesCriteria()
    {
        var items = new[]
        {
            Income(100),
            Expense("Makanan", 50, new DateOnly(2026, 11, 2), "Makan malam"),
            Expense("Makanan", 30, new DateOnly(2026, 11, 5), "Sarapan"),
            Expense("Tagihan", 70)
        };

        var result = TransactionAnalytics.Filter(items, new TransactionFilter(Type: TransactionType.Expense, Category: "Makanan"));

        Assert.Equal(["Sarapan", "Makan malam"], result.Select(t => t.Description)); // terbaru dulu
    }

    [Fact]
    public void Filter_Empty_ReturnsEverythingNewestFirst()
    {
        var items = new[] { Income(1, new DateOnly(2026, 1, 1)), Income(1, new DateOnly(2026, 3, 1)) };

        var result = TransactionAnalytics.Filter(items, new TransactionFilter());

        Assert.Equal(new DateOnly(2026, 3, 1), result[0].Date);
    }

    [Fact]
    public void MonthlyTrend_BucketsByMonth_AcrossYearBoundary_IncludingEmptyMonths()
    {
        var items = new[]
        {
            Income(1_000, new DateOnly(2025, 12, 5)),
            Expense("Makanan", 300, new DateOnly(2025, 12, 20)),
            Expense("Makanan", 200, new DateOnly(2026, 2, 1)),
            Expense("Makanan", 999, new DateOnly(2025, 10, 1)),  // di luar rentang
            Expense("Makanan", 999, new DateOnly(2026, 3, 1))    // di luar rentang
        };

        var trend = TransactionAnalytics.MonthlyTrend(items, new DateOnly(2026, 2, 14), months: 3);

        Assert.Collection(trend,
            dec => { Assert.Equal((2025, 12), (dec.Year, dec.Month)); Assert.Equal(1_000m, dec.Income); Assert.Equal(300m, dec.Expense); Assert.Equal(700m, dec.Balance); },
            jan => { Assert.Equal((2026, 1), (jan.Year, jan.Month)); Assert.Equal(0m, jan.Income + jan.Expense); },
            feb => { Assert.Equal((2026, 2), (feb.Year, feb.Month)); Assert.Equal(200m, feb.Expense); });
    }

    [Theory]
    [InlineData(120, 100, 20)]
    [InlineData(50, 200, -75)]
    [InlineData(100, 100, 0)]
    public void PercentChange_CalculatesRelativeChange(decimal current, decimal previous, decimal expected) =>
        Assert.Equal(expected, TransactionAnalytics.PercentChange(current, previous));

    [Fact]
    public void PercentChange_PreviousZero_ReturnsNull() =>
        Assert.Null(TransactionAnalytics.PercentChange(100, 0));

    [Fact]
    public void SavingsRate_IsBalanceDividedByIncome()
    {
        Assert.Equal(25m, TransactionAnalytics.SavingsRate(new MonthlySummary(4_000, 3_000)));
        Assert.Equal(-50m, TransactionAnalytics.SavingsRate(new MonthlySummary(2_000, 3_000)));
        Assert.Null(TransactionAnalytics.SavingsRate(new MonthlySummary(0, 500)));
    }

    [Fact]
    public void TopCategories_FoldsSmallestIntoLainnya()
    {
        var totals = new List<CategoryTotal>
        {
            new("Tagihan", 500, 50), new("Makanan", 200, 20), new("Belanja", 150, 15),
            new("Lainnya", 80, 8), new("Hiburan", 50, 5), new("Kesehatan", 20, 2)
        };

        var top = TransactionAnalytics.TopCategories(totals, maxParts: 4);

        Assert.Equal(["Tagihan", "Makanan", "Belanja", "Lainnya"], top.Select(c => c.Category));
        Assert.Equal(150m, top[^1].Total);    // 80 + 50 + 20
        Assert.Equal(15m, top[^1].Percentage);
        Assert.Equal(totals.Sum(c => c.Total), top.Sum(c => c.Total));
    }

    [Fact]
    public void TopCategories_FewParts_ReturnsUnchanged()
    {
        var totals = new List<CategoryTotal> { new("Tagihan", 1, 100) };

        Assert.Same(totals, TransactionAnalytics.TopCategories(totals, maxParts: 6));
    }
}
