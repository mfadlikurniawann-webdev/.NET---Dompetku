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

    public Task<bool> DeleteAsync(Guid id, CancellationToken cancellationToken = default) =>
        Task.FromResult(_items.RemoveAll(t => t.Id == id) > 0);

    public Task ClearAsync(CancellationToken cancellationToken = default)
    {
        _items.Clear();
        return Task.CompletedTask;
    }
}
