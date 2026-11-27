using DompetKu.Core.Abstractions;
using DompetKu.Core.Models;

namespace DompetKu.Core.Services;

/// <summary>Anggaran bulanan per kategori pengeluaran.</summary>
public sealed class BudgetService(IBudgetRepository repository)
{
    public Task<IReadOnlyDictionary<string, decimal>> GetAllAsync(CancellationToken cancellationToken = default) =>
        repository.GetAllAsync(cancellationToken);

    /// <summary>Mengatur batas anggaran. Nilai 0 menghapus anggaran kategori tersebut.</summary>
    public async Task SetAsync(string category, decimal limit, CancellationToken cancellationToken = default)
    {
        if (!Categories.Expense.Contains(category))
            throw new ArgumentException($"Kategori '{category}' bukan kategori pengeluaran.", nameof(category));
        if (limit < 0)
            throw new ArgumentException("Anggaran tidak boleh negatif.", nameof(limit));
        if (limit > TransactionService.MaxAmount)
            throw new ArgumentException("Anggaran terlalu besar.", nameof(limit));

        var budgets = new Dictionary<string, decimal>(await repository.GetAllAsync(cancellationToken));
        if (limit == 0) budgets.Remove(category);
        else budgets[category] = limit;

        await repository.SaveAllAsync(budgets, cancellationToken);
    }

    public Task ClearAsync(CancellationToken cancellationToken = default) =>
        repository.SaveAllAsync(new Dictionary<string, decimal>(), cancellationToken);

    /// <summary>Membandingkan pengeluaran sebulan dengan anggaran. Yang paling kritis di urutan pertama.</summary>
    public static IReadOnlyList<BudgetStatus> Evaluate(
        IEnumerable<Transaction> monthTransactions, IReadOnlyDictionary<string, decimal> budgets)
    {
        var spent = monthTransactions
            .Where(t => t.Type == TransactionType.Expense)
            .GroupBy(t => t.Category)
            .ToDictionary(g => g.Key, g => g.Sum(t => t.Amount));

        return budgets
            .Where(b => b.Value > 0)
            .Select(b => new BudgetStatus(b.Key, b.Value, spent.GetValueOrDefault(b.Key)))
            .OrderByDescending(s => s.Percent)
            .ThenBy(s => s.Category)
            .ToList();
    }
}
