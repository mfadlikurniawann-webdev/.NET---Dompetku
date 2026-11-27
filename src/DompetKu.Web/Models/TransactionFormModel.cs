using System.ComponentModel.DataAnnotations;
using DompetKu.Core.Models;
using DompetKu.Core.Services;

namespace DompetKu.Web.Models;

/// <summary>Model untuk form input (validasi tampilan). Validasi bisnis tetap ada di TransactionService.</summary>
public sealed class TransactionFormModel
{
    /// <summary>Terisi saat mengedit; null saat menambah transaksi baru.</summary>
    public Guid? Id { get; set; }

    [Required(ErrorMessage = "Keterangan wajib diisi.")]
    [StringLength(TransactionService.MaxDescriptionLength, ErrorMessage = "Keterangan maksimal 100 karakter.")]
    public string Description { get; set; } = string.Empty;

    // Nullable supaya kolom tampil kosong (bukan "0") saat form dibuka
    [Required(ErrorMessage = "Nominal wajib diisi.")]
    [Range(1d, 1_000_000_000_000d, ErrorMessage = "Nominal harus antara 1 dan 1 triliun.")]
    public decimal? Amount { get; set; }

    public TransactionType Type { get; set; } = TransactionType.Expense;

    [Required(ErrorMessage = "Pilih kategori.")]
    public string Category { get; set; } = Categories.Expense[0];

    public DateOnly Date { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    public static TransactionFormModel From(Transaction t) => new()
    {
        Id = t.Id,
        Description = t.Description,
        Amount = t.Amount,
        Type = t.Type,
        Category = t.Category,
        Date = t.Date
    };
}
