using DompetKu.Core.Infrastructure;
using DompetKu.Core.Models;
using DompetKu.Core.Services;
using static DompetKu.Core.Tests.TestData;

namespace DompetKu.Core.Tests;

public class DataTransferServiceTests
{
    private readonly InMemoryTransactionRepository _transactions = new();
    private readonly InMemoryBudgetRepository _budgets = new();
    private readonly DataTransferService _service;

    public DataTransferServiceTests() => _service = new DataTransferService(_transactions, _budgets);

    [Fact]
    public void ToCsv_WritesHeaderSignedAmountsAndOldestFirst()
    {
        var csv = DataTransferService.ToCsv(
        [
            Expense("Makanan", 25_000, new DateOnly(2026, 11, 3), "Makan siang"),
            Income(8_500_000, new DateOnly(2026, 11, 1), "Gaji")
        ]);

        Assert.Equal(
            "Tanggal,Keterangan,Jenis,Kategori,Nominal\r\n" +
            "2026-11-01,Gaji,Pemasukan,Gaji,8500000\r\n" +
            "2026-11-03,Makan siang,Pengeluaran,Makanan,-25000\r\n",
            csv);
    }

    [Theory]
    [InlineData("Kopi, roti", "\"Kopi, roti\"")]
    [InlineData("Buku \"C#\"", "\"Buku \"\"C#\"\"\"")]
    [InlineData("=1+1", "'=1+1")]              // cegah formula injection di Excel
    [InlineData("@SUM(A1)", "'@SUM(A1)")]
    public void ToCsv_EscapesSpecialValues(string description, string expectedField)
    {
        var csv = DataTransferService.ToCsv([Expense("Makanan", 1, description: description)]);

        Assert.Contains($",{expectedField},Pengeluaran,", csv);
    }

    [Fact]
    public async Task Backup_ThenRestore_RoundTripsAllData()
    {
        var original = Expense("Makanan", 25_000, new DateOnly(2026, 11, 3), "Makan siang");
        await _transactions.AddAsync(original);
        await _budgets.SaveAllAsync(new Dictionary<string, decimal> { ["Makanan"] = 900_000 });

        var json = await _service.CreateBackupAsync(new DateTimeOffset(2026, 11, 27, 10, 0, 0, TimeSpan.Zero));

        await _transactions.ClearAsync();
        await _budgets.SaveAllAsync(new Dictionary<string, decimal>());

        var parsed = DataTransferService.ParseBackup(json);
        await _service.RestoreAsync(parsed);

        Assert.Equal(original, Assert.Single(await _transactions.GetAllAsync()));
        Assert.Equal(900_000m, (await _budgets.GetAllAsync())["Makanan"]);
    }

    [Theory]
    [InlineData("bukan json")]
    [InlineData("{}")]
    [InlineData("""{"Version":99,"CreatedAt":"2026-11-27T00:00:00+00:00","Transactions":[],"Budgets":{}}""")]
    [InlineData("""{"Version":1,"CreatedAt":"2026-11-27T00:00:00+00:00","Transactions":[],"Budgets":{"Gaji":100}}""")]
    public void ParseBackup_InvalidFile_ThrowsFormatException(string json) =>
        Assert.Throws<FormatException>(() => DataTransferService.ParseBackup(json));

    [Fact]
    public void ParseBackup_InvalidTransaction_ThrowsWithDescription()
    {
        const string json = """
            {"Version":1,"CreatedAt":"2026-11-27T00:00:00+00:00","Budgets":{},
             "Transactions":[{"Id":"7d3f2a1e-0000-4000-8000-000000000001","Description":"Rusak","Amount":-5,
                              "Type":1,"Category":"Makanan","Date":"2026-11-01"}]}
            """;

        var ex = Assert.Throws<FormatException>(() => DataTransferService.ParseBackup(json));
        Assert.Contains("Rusak", ex.Message);
    }

    [Fact]
    public void SampleData_CoversSixMonths_NeverInTheFuture_AndPassesValidation()
    {
        var today = new DateOnly(2026, 11, 2);

        var items = SampleData.Transactions(today);

        Assert.All(items, t => Assert.InRange(t.Date, new DateOnly(2026, 6, 1), today));
        Assert.Equal(6, items.Select(t => (t.Date.Year, t.Date.Month)).Distinct().Count());
        Assert.All(items, t => TransactionService.CreateValidated(t.Id, t.Description, t.Amount, t.Type, t.Category, t.Date));
        Assert.All(SampleData.Budgets.Keys, c => Assert.Contains(c, Categories.Expense));
    }

    [Fact]
    public async Task SampleDataSeeder_FillsTransactionsAndBudgets()
    {
        var seeder = new SampleDataSeeder(new TransactionService(_transactions), new BudgetService(_budgets));

        await seeder.SeedAsync(new DateOnly(2026, 11, 27));

        Assert.True((await _transactions.GetAllAsync()).Count > 50);
        Assert.Equal(SampleData.Budgets.Count, (await _budgets.GetAllAsync()).Count);
    }
}
