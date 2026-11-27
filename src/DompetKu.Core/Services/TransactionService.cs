using DompetKu.Core.Abstractions;
using DompetKu.Core.Models;

namespace DompetKu.Core.Services;

/// <summary>Aturan bisnis transaksi: validasi, tambah, ubah, hapus, query per bulan.</summary>
public sealed class TransactionService(ITransactionRepository repository)
{
    public const int MaxDescriptionLength = 100;
    public const decimal MaxAmount = 1_000_000_000_000m; // Rp 1 triliun

    public async Task<Transaction> AddAsync(
        string description, decimal amount, TransactionType type, string category, DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var transaction = CreateValidated(Guid.NewGuid(), description, amount, type, category, date);
        await repository.AddAsync(transaction, cancellationToken);
        return transaction;
    }

    public async Task<Transaction> UpdateAsync(
        Guid id, string description, decimal amount, TransactionType type, string category, DateOnly date,
        CancellationToken cancellationToken = default)
    {
        var transaction = CreateValidated(id, description, amount, type, category, date);
        if (!await repository.UpdateAsync(transaction, cancellationToken))
            throw new KeyNotFoundException("Transaksi tidak ditemukan. Mungkin sudah dihapus.");
        return transaction;
    }

    public Task<IReadOnlyList<Transaction>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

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

    /// <summary>Mengembalikan transaksi yang baru dihapus (fitur "Urungkan"). Aman dipanggil dua kali.</summary>
    public async Task RestoreAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        var valid = CreateValidated(transaction.Id, transaction.Description, transaction.Amount,
            transaction.Type, transaction.Category, transaction.Date);

        var all = await repository.GetAllAsync(cancellationToken);
        if (all.Any(t => t.Id == valid.Id)) return;
        await repository.AddAsync(valid, cancellationToken);
    }

    public Task ClearAsync(CancellationToken cancellationToken = default) =>
        repository.ClearAsync(cancellationToken);

    /// <summary>
    /// Satu-satunya pintu untuk membuat <see cref="Transaction"/> yang valid.
    /// Dipakai saat tambah, ubah, dan saat memulihkan backup.
    /// </summary>
    public static Transaction CreateValidated(
        Guid id, string description, decimal amount, TransactionType type, string category, DateOnly date)
    {
        description = description?.Trim() ?? string.Empty;

        if (id == Guid.Empty)
            throw new ArgumentException("Id transaksi tidak valid.", nameof(id));
        if (description.Length == 0)
            throw new ArgumentException("Keterangan wajib diisi.", nameof(description));
        if (description.Length > MaxDescriptionLength)
            throw new ArgumentException($"Keterangan maksimal {MaxDescriptionLength} karakter.", nameof(description));
        if (amount <= 0)
            throw new ArgumentException("Nominal harus lebih dari 0.", nameof(amount));
        if (amount > MaxAmount)
            throw new ArgumentException("Nominal terlalu besar.", nameof(amount));
        if (!Enum.IsDefined(type))
            throw new ArgumentException("Jenis transaksi tidak valid.", nameof(type));
        if (category is null || !Categories.For(type).Contains(category))
            throw new ArgumentException($"Kategori '{category}' tidak valid untuk jenis transaksi ini.", nameof(category));

        return new Transaction
        {
            Id = id,
            Description = description,
            Amount = amount,
            Type = type,
            Category = category,
            Date = date
        };
    }
}
