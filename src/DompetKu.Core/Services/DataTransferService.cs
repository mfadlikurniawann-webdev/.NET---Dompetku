using System.Globalization;
using System.Text;
using System.Text.Json;
using DompetKu.Core.Abstractions;
using DompetKu.Core.Models;

namespace DompetKu.Core.Services;

/// <summary>Ekspor CSV, backup JSON, dan pemulihan (restore) data.</summary>
public sealed class DataTransferService(ITransactionRepository transactions, IBudgetRepository budgets)
{
    public const int BackupVersion = 1;

    private static readonly JsonSerializerOptions BackupJson = new() { WriteIndented = true };

    public async Task<string> CreateBackupAsync(DateTimeOffset now, CancellationToken cancellationToken = default)
    {
        var data = new BackupData(
            BackupVersion,
            now,
            await transactions.GetAllAsync(cancellationToken),
            await budgets.GetAllAsync(cancellationToken));
        return JsonSerializer.Serialize(data, BackupJson);
    }

    /// <summary>Membaca & memvalidasi file backup. Melempar <see cref="FormatException"/> jika tidak valid.</summary>
    public static BackupData ParseBackup(string json)
    {
        BackupData? data;
        try
        {
            data = JsonSerializer.Deserialize<BackupData>(json);
        }
        catch (JsonException)
        {
            throw new FormatException("File bukan backup DompetKu yang valid.");
        }

        if (data is null || data.Transactions is null || data.Budgets is null)
            throw new FormatException("File bukan backup DompetKu yang valid.");
        if (data.Version != BackupVersion)
            throw new FormatException($"Versi backup {data.Version} tidak didukung.");

        var validated = new List<Transaction>(data.Transactions.Count);
        var ids = new HashSet<Guid>();
        foreach (var t in data.Transactions)
        {
            try
            {
                validated.Add(TransactionService.CreateValidated(t.Id, t.Description, t.Amount, t.Type, t.Category, t.Date));
            }
            catch (ArgumentException ex)
            {
                throw new FormatException($"Transaksi \"{t.Description}\" tidak valid: {ex.Message.Split(" (Parameter")[0]}");
            }
            if (!ids.Add(t.Id))
                throw new FormatException("File backup berisi transaksi ganda.");
        }

        foreach (var (category, limit) in data.Budgets)
        {
            if (!Categories.Expense.Contains(category) || limit < 0)
                throw new FormatException($"Anggaran untuk '{category}' tidak valid.");
        }

        return data with { Transactions = validated };
    }

    public async Task RestoreAsync(BackupData data, CancellationToken cancellationToken = default)
    {
        await transactions.ReplaceAllAsync(data.Transactions, cancellationToken);
        await budgets.SaveAllAsync(data.Budgets, cancellationToken);
    }

    /// <summary>CSV (RFC 4180) yang bisa dibuka di Excel / Google Sheets. Pengeluaran bernilai negatif.</summary>
    public static string ToCsv(IEnumerable<Transaction> items)
    {
        var sb = new StringBuilder("Tanggal,Keterangan,Jenis,Kategori,Nominal\r\n");
        foreach (var t in items.OrderBy(t => t.Date).ThenBy(t => t.Description))
        {
            var signed = t.Type == TransactionType.Expense ? -t.Amount : t.Amount;
            sb.Append(t.Date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)).Append(',')
              .Append(CsvField(t.Description)).Append(',')
              .Append(t.Type == TransactionType.Income ? "Pemasukan" : "Pengeluaran").Append(',')
              .Append(CsvField(t.Category)).Append(',')
              .Append(signed.ToString(CultureInfo.InvariantCulture)).Append("\r\n");
        }
        return sb.ToString();
    }

    private static string CsvField(string value)
    {
        // Cegah "CSV injection": teks yang diawali = + - @ bisa dieksekusi sebagai rumus oleh Excel
        if (value.Length > 0 && "=+-@\t\r".Contains(value[0]))
            value = "'" + value;

        var needsQuotes = value.IndexOfAny([',', '"', '\n', '\r']) >= 0 || value != value.Trim();
        return needsQuotes ? $"\"{value.Replace("\"", "\"\"")}\"" : value;
    }
}
