using DompetKu.Core.Infrastructure;
using DompetKu.Core.Models;
using DompetKu.Core.Services;

namespace DompetKu.Core.Tests;

public class TransactionServiceTests
{
    private readonly InMemoryTransactionRepository _repository = new();
    private readonly TransactionService _service;

    public TransactionServiceTests() => _service = new TransactionService(_repository);

    [Fact]
    public async Task AddAsync_ValidInput_SavesTrimmedTransaction()
    {
        var result = await _service.AddAsync("  Makan siang  ", 25_000, TransactionType.Expense, "Makanan", new DateOnly(2026, 11, 3));

        Assert.Equal("Makan siang", result.Description);
        var saved = Assert.Single(await _repository.GetAllAsync());
        Assert.Equal(result, saved);
    }

    [Theory]
    [InlineData("", 10_000, "description")]
    [InlineData("   ", 10_000, "description")]
    [InlineData("Kopi", 0, "amount")]
    [InlineData("Kopi", -5_000, "amount")]
    public async Task AddAsync_InvalidInput_Throws(string description, decimal amount, string expectedParam)
    {
        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AddAsync(description, amount, TransactionType.Expense, "Makanan", new DateOnly(2026, 11, 1)));

        Assert.Equal(expectedParam, ex.ParamName);
        Assert.Empty(await _repository.GetAllAsync());
    }

    [Fact]
    public async Task AddAsync_DescriptionTooLong_Throws()
    {
        var longText = new string('a', TransactionService.MaxDescriptionLength + 1);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AddAsync(longText, 1_000, TransactionType.Expense, "Makanan", new DateOnly(2026, 11, 1)));
    }

    [Fact]
    public async Task AddAsync_CategoryNotMatchingType_Throws()
    {
        // "Gaji" adalah kategori pemasukan, bukan pengeluaran
        var ex = await Assert.ThrowsAsync<ArgumentException>(() =>
            _service.AddAsync("Salah kategori", 1_000, TransactionType.Expense, "Gaji", new DateOnly(2026, 11, 1)));

        Assert.Equal("category", ex.ParamName);
    }

    [Fact]
    public async Task GetByMonthAsync_ReturnsOnlyThatMonth_NewestFirst()
    {
        await _service.AddAsync("Oktober", 1_000, TransactionType.Expense, "Makanan", new DateOnly(2026, 10, 31));
        await _service.AddAsync("Awal Nov", 1_000, TransactionType.Expense, "Makanan", new DateOnly(2026, 11, 1));
        await _service.AddAsync("Akhir Nov", 1_000, TransactionType.Expense, "Makanan", new DateOnly(2026, 11, 30));
        await _service.AddAsync("Nov tahun lalu", 1_000, TransactionType.Expense, "Makanan", new DateOnly(2025, 11, 15));

        var result = await _service.GetByMonthAsync(2026, 11);

        Assert.Equal(["Akhir Nov", "Awal Nov"], result.Select(t => t.Description));
    }

    [Fact]
    public async Task DeleteAsync_RemovesTransaction()
    {
        var t = await _service.AddAsync("Hapus saya", 1_000, TransactionType.Expense, "Lainnya", new DateOnly(2026, 11, 1));

        Assert.True(await _service.DeleteAsync(t.Id));
        Assert.False(await _service.DeleteAsync(t.Id));
        Assert.Empty(await _repository.GetAllAsync());
    }

    [Fact]
    public async Task SeedSampleDataAsync_EarlyInMonth_NeverCreatesFutureDates()
    {
        var today = new DateOnly(2026, 11, 2);

        await _service.SeedSampleDataAsync(today);

        var all = await _repository.GetAllAsync();
        Assert.NotEmpty(all);
        Assert.All(all, t => Assert.InRange(t.Date, new DateOnly(2026, 11, 1), today));
    }
}
