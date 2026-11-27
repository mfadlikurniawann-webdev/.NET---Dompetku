using System.Text.Json;
using DompetKu.Core.Abstractions;
using DompetKu.Core.Models;
using Microsoft.JSInterop;

namespace DompetKu.Web.Services;

/// <summary>
/// Menyimpan transaksi sebagai JSON di localStorage browser,
/// jadi aplikasi tidak butuh server/database sama sekali.
/// </summary>
public sealed class LocalStorageTransactionRepository(IJSRuntime js) : ITransactionRepository
{
    private const string StorageKey = "dompetku.transactions.v1";
    private List<Transaction>? _cache;

    public async Task<IReadOnlyList<Transaction>> GetAllAsync(CancellationToken cancellationToken = default) =>
        (await LoadAsync(cancellationToken)).ToList();

    public async Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        var items = await LoadAsync(cancellationToken);
        items.Add(transaction);
        await SaveAsync(items, cancellationToken);
    }

    public async Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var items = await LoadAsync(cancellationToken);
        if (items.RemoveAll(t => t.Id == id) == 0) return false;
        await SaveAsync(items, cancellationToken);
        return true;
    }

    public async Task ClearAsync(CancellationToken cancellationToken = default)
    {
        _cache = [];
        await js.InvokeVoidAsync("localStorage.removeItem", cancellationToken, StorageKey);
    }

    private async Task<List<Transaction>> LoadAsync(CancellationToken cancellationToken)
    {
        if (_cache is not null) return _cache;

        var json = await js.InvokeAsync<string?>("localStorage.getItem", cancellationToken, StorageKey);
        try
        {
            _cache = string.IsNullOrWhiteSpace(json)
                ? []
                : JsonSerializer.Deserialize<List<Transaction>>(json) ?? [];
        }
        catch (JsonException)
        {
            _cache = []; // data rusak/format lama -> mulai dari kosong
        }
        return _cache;
    }

    private ValueTask SaveAsync(List<Transaction> items, CancellationToken cancellationToken) =>
        js.InvokeVoidAsync("localStorage.setItem", cancellationToken, StorageKey, JsonSerializer.Serialize(items));
}
