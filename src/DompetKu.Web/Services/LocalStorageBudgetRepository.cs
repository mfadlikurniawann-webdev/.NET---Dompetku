using DompetKu.Core.Abstractions;

namespace DompetKu.Web.Services;

public sealed class LocalStorageBudgetRepository(BrowserStorage storage) : IBudgetRepository
{
    private const string StorageKey = "dompetku.budgets.v1";
    private Dictionary<string, decimal>? _cache;

    public async Task<IReadOnlyDictionary<string, decimal>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        _cache ??= await storage.GetAsync<Dictionary<string, decimal>>(StorageKey, cancellationToken) ?? [];
        return new Dictionary<string, decimal>(_cache);
    }

    public async Task SaveAllAsync(IReadOnlyDictionary<string, decimal> budgets, CancellationToken cancellationToken = default)
    {
        _cache = new Dictionary<string, decimal>(budgets);
        await storage.SetAsync(StorageKey, _cache, cancellationToken);
    }
}
