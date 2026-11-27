namespace DompetKu.Core.Models;

/// <summary>Satu catatan pemasukan atau pengeluaran.</summary>
public sealed record Transaction
{
    public Guid Id { get; init; } = Guid.NewGuid();
    public required string Description { get; init; }
    public required decimal Amount { get; init; }
    public required TransactionType Type { get; init; }
    public required string Category { get; init; }
    public required DateOnly Date { get; init; }
}
