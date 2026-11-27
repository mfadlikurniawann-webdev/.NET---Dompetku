using DompetKu.Core.Abstractions;
using DompetKu.Core.Models;

namespace DompetKu.Web.Services;

/// <summary>
/// Menyimpan transaksi sebagai JSON di localStorage browser,
/// jadi aplikasi tidak butuh server/database sama sekali.
/// </summary>
public sealed class LocalStorageTransactionRepository(BrowserStorage storage) : ITransactionRepository
{
    private const string StorageKey = "dompetku.transactions.v1";
    private List<Transaction>? _cache;

    public async Task<IReadOnlyList<Transaction>> GetAllAsync(CancellationToken cancellationToken = default) =>
        (await LoadAsync(cancellationToken)).ToList();

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        var items = await LoadAsync(cancellationToken);
        items.Add(transaction);
        await storage.SetAsync(StorageKey, items, cancellationToken);
    }

    public async Task<bool> UpdateAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        var items = await LoadAsync(cancellationToken);
        var index = items.FindIndex(t => t.Id == transaction.Id);
        if (index < 0) return false;
        items[index] = transaction;
        await storage.SetAsync(StorageKey, items, cancellationToken);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var items = await LoadAsync(cancellationToken);
        if (items.RemoveAll(t => t.Id == id) == 0) return false;
        await storage.SetAsync(StorageKey, items, cancellationToken);
        return true;
    }

    public async Task ReplaceAllAsync(IEnumerable<Transaction> transactions, CancellationToken cancellationToken = default)
    {
        _cache = transactions.ToList();
        await storage.SetAsync(StorageKey, _cache, cancellationToken);
    }

    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        _cache = [];
        await storage.RemoveAsync(StorageKey, cancellationToken);
    }

    private async Task<List<Transaction>> LoadAsync(CancellationToken cancellationToken) =>
        _cache ??= await storage.GetAsync<List<Transaction>>(StorageKey, cancellationToken) ?? [];
}
