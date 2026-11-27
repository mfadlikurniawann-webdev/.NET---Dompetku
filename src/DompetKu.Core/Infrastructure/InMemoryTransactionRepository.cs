using DompetKu.Core.Abstractions;
using DompetKu.Core.Models;

namespace DompetKu.Core.Infrastructure;

/// <summary>Implementasi sederhana di memori — dipakai untuk unit test.</summary>
public sealed class InMemoryTransactionRepository : ITransactionRepository
{
    private readonly List<Transaction> _items = [];

    public Task<IReadOnlyList<Transaction>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyList<Transaction>>(_items.ToList());

    public Task AddAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        _items.Add(transaction);
        return Task.CompletedTask;
    }

    public Task<bool> UpdateAsync(Transaction transaction, CancellationToken cancellationToken = default)
    {
        var index = _items.FindIndex(t => t.Id == transaction.Id);
        if (index < 0) return Task.FromResult(false);
        _items[index] = transaction;
        return Task.FromResult(true);
    }

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.RemoveAll(t => t.Id == id) > 0);

    public Task ReplaceAllAsync(IEnumerable<Transaction> transactions, CancellationToken cancellationToken = default)
    {
        _items.Clear();
        _items.AddRange(transactions);
        return Task.CompletedTask;
    }

    public Task ClearAsync(CancellationToken cancellationToken = default)
    {
        _items.Clear();
        return Task.CompletedTask;
    }
}
