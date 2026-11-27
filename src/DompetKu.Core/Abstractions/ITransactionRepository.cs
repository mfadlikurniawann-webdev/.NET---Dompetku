using DompetKu.Core.Models;

namespace DompetKu.Core.Abstractions;

/// <summary>
/// Kontrak penyimpanan data. Core tidak peduli data disimpan di mana
/// (memori, localStorage browser, database) — itulah gunanya interface.
/// </summary>
public interface ITransactionRepository
{
    Task<IReadOnlyList<Transaction>> GetAllAsync(CancellationToken cancellationToken = default);
    Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default);

    /// <returns><c>false</c> jika transaksi dengan Id tersebut tidak ada.</returns>
    Task<bool> UpdateAsync(Transaction transaction, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);

    /// <summary>Mengganti seluruh data (dipakai saat restore backup).</summary>
    Task ReplaceAllAsync(IEnumerable<Transaction> transactions, CancellationToken cancellationToken = default);

    Task ClearAsync(CancellationToken cancellationToken = default);
}
