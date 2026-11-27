namespace DompetKu.Core.Abstractions;

/// <summary>Menyimpan batas anggaran bulanan per kategori pengeluaran.</summary>
public interface IBudgetRepository
{
    Task<IReadOnlyDictionary<string, decimal>> GetAllAsync(CancellationToken cancellationToken = default);
    Task SaveAllAsync(IReadOnlyDictionary<string, decimal> budgets, CancellationToken cancellationToken = default);
}
