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
    Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default);
    Task ClearAsync(CancellationToken cancellationToken = default);
}
