using DompetKu.Core.Models;

namespace DompetKu.Core.Services;

/// <summary>Data contoh 6 bulan supaya demo langsung terlihat hidup (grafik tren, anggaran, dll).</summary>
public static class SampleData
{
    public static IReadOnlyDictionary<string, decimal> Budgets { get; } = new Dictionary<string, decimal>
    {
        ["Makanan"] = 900_000,
        ["Transportasi"] = 450_000,
        ["Tagihan"] = 2_200_000,
        ["Belanja"] = 1_000_000,
        ["Hiburan"] = 300_000
    };

    /// <summary>Transaksi untuk <paramref name="months"/> bulan terakhir. Tidak pernah membuat tanggal setelah <paramref name="today"/>.</summary>
    public static IReadOnlyList<Transaction> Transactions(DateOnly today, int months = 6)
    {
        var result = new List<Transaction>();
        var currentMonth = new DateOnly(today.Year, today.Month, 1);

        for (var k = months - 1; k >= 0; k--) // k = berapa bulan yang lalu
        {
            var first = currentMonth.AddMonths(-k);

            void Add(int day, string description, decimal amount, TransactionType type, string category)
            {
                var date = first.AddDays(Math.Min(day, DateTime.DaysInMonth(first.Year, first.Month)) - 1);
                if (date > today) return;
                result.Add(new Transaction { Description = description, Amount = amount, Type = type, Category = category, Date = date });
            }

            const TransactionType In = TransactionType.Income, Out = TransactionType.Expense;

            Add(1, "Gaji bulanan", 8_500_000, In, "Gaji");
            if (k % 2 == 0) Add(15, "Project website klien", 1_500_000 + k * 250_000, In, "Freelance");
            if (k == 2) Add(20, "Bonus kinerja", 2_000_000, In, "Bonus");

            Add(2, "Bayar kos", 1_500_000, Out, "Tagihan");
            Add(5, "Langganan internet", 300_000, Out, "Tagihan");
            Add(6, "Token listrik", 250_000 + k * 15_000, Out, "Tagihan");
            Add(4, "Belanja bulanan", 800_000 + (k % 3) * 150_000, Out, "Belanja");
            Add(10, "Makan siang kantor", 550_000 + k * 40_000, Out, "Makanan");
            Add(18, "Kopi & camilan", 120_000, Out, "Makanan");
            Add(9, "Bensin & parkir", 300_000 + (k % 2) * 80_000, Out, "Transportasi");

            if (k % 2 == 1) Add(20, "Nonton bioskop", 120_000, Out, "Hiburan");
            else Add(22, "Tiket konser", 450_000, Out, "Hiburan");

            if (k == 3) Add(14, "Periksa ke dokter", 350_000, Out, "Kesehatan");
            if (k == 1) Add(25, "Kado ulang tahun teman", 250_000, Out, "Lainnya");
            if (k == 4) Add(12, "Sepatu lari", 650_000, Out, "Belanja");
        }

        return result;
    }
}

/// <summary>Mengisi penyimpanan dengan <see cref="SampleData"/> melalui service (sehingga tetap tervalidasi).</summary>
public sealed class SampleDataSeeder(TransactionService transactions, BudgetService budgets)
{
    public async Task SeedAsync(DateOnly today, CancellationToken cancellationToken = default)
    {
        foreach (var t in SampleData.Transactions(today))
            await transactions.AddAsync(t.Description, t.Amount, t.Type, t.Category, t.Date, cancellationToken);

        foreach (var (category, limit) in SampleData.Budgets)
            await budgets.SetAsync(category, limit, cancellationToken);
    }
}
