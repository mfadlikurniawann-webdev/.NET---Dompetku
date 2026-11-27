using DompetKu.Core.Abstractions;
using DompetKu.Core.Models;

namespace DompetKu.Core.Services;

/// <summary>Aturan bisnis aplikasi: validasi, query per bulan, data contoh.</summary>
public sealed class TransactionService(ITransactionRepository repository)
{
    public const int MaxDescriptionLength = 100;

    public async Task<Transaction> AddAsync(
        string description, decimal amount, TransactionType type, string category, DateOnly date,
        CancellationToken cancellationToken = default)
    {
        description = description?.Trim() ?? string.Empty;

        if (description.Length == 0)
            throw new ArgumentException("Keterangan wajib diisi.", nameof(description));
        if (description.Length > MaxDescriptionLength)
            throw new ArgumentException($"Keterangan maksimal {MaxDescriptionLength} karakter.", nameof(description));
        if (amount <= 0)
            throw new ArgumentException("Nominal harus lebih dari 0.", nameof(amount));
        if (!Enum.IsDefined(type))
            throw new ArgumentException("Jenis transaksi tidak valid.", nameof(type));
        if (!Categories.For(type).Contains(category))
            throw new ArgumentException($"Kategori '{category}' tidak valid untuk jenis transaksi ini.", nameof(category));

        var transaction = new Transaction
        {
            Description = description,
            Amount = amount,
            Type = type,
            Category = category,
            Date = date
        };

        await repository.AddAsync(transaction, cancellationToken);
        return transaction;
    }

    public async Task<IReadOnlyList<Transaction>> GetByMonthAsync(
        int year, int month, CancellationToken cancellationToken = default)
    {
        var all = await repository.GetAllAsync(cancellationToken);
        return all
            .Where(t => t.Date.Year == year && t.Date.Month == month)
            .OrderByDescending(t => t.Date)
            .ThenBy(t => t.Description)
            .ToList();
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        repository.DeleteAsync(id, cancellationToken);

    public Task ClearAsync(CancellationToken cancellationToken = default) =>
        repository.ClearAsync(cancellationToken);

    /// <summary>Mengisi data contoh di bulan <paramref name="today"/> supaya demo langsung terlihat hidup.</summary>
    public async Task SeedSampleDataAsync(DateOnly today, CancellationToken cancellationToken = default)
    {
        var first = new DateOnly(today.Year, today.Month, 1);
        DateOnly Day(int d) => first.AddDays(Math.Min(d, today.Day) - 1);

        await AddAsync("Gaji bulanan", 8_500_000, TransactionType.Income, "Gaji", Day(1), cancellationToken);
        await AddAsync("Project website klien", 2_000_000, TransactionType.Income, "Freelance", Day(10), cancellationToken);
        await AddAsync("Bayar kos", 1_500_000, TransactionType.Expense, "Tagihan", Day(2), cancellationToken);
        await AddAsync("Belanja bulanan", 950_000, TransactionType.Expense, "Belanja", Day(3), cancellationToken);
        await AddAsync("Makan siang kantor", 600_000, TransactionType.Expense, "Makanan", Day(8), cancellationToken);
        await AddAsync("Bensin & parkir", 350_000, TransactionType.Expense, "Transportasi", Day(9), cancellationToken);
        await AddAsync("Langganan internet", 300_000, TransactionType.Expense, "Tagihan", Day(5), cancellationToken);
        await AddAsync("Nonton bioskop", 120_000, TransactionType.Expense, "Hiburan", Day(12), cancellationToken);
    }
}
