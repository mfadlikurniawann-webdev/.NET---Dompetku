using DompetKu.Core.Abstractions;

namespace DompetKu.Core.Infrastructure;

/// <summary>Implementasi di memori — dipakai untuk unit test.</summary>
public sealed class InMemoryBudgetRepository : IBudgetRepository
{
    private Dictionary<string, decimal> _budgets = [];

    public Task<IReadOnlyDictionary<string, decimal>> GetAllAsync(CancellationToken cancellationToken = default) =>
        Task.FromResult<IReadOnlyDictionary<string, decimal>>(new Dictionary<string, decimal>(_budgets));

    public Task SaveAllAsync(IReadOnlyDictionary<string, decimal> budgets, CancellationToken cancellationToken = default)
    {
        _budgets = new Dictionary<string, decimal>(budgets);
        return Task.CompletedTask;
    }
}
