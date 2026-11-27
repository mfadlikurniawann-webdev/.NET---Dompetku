using DompetKu.Core.Models;

namespace DompetKu.Web.Models;

/// <summary>
/// Warna grafik per kategori pengeluaran. Warna mengikuti kategorinya (bukan urutan/peringkat),
/// jadi "Makanan" selalu berwarna sama di semua grafik. Nilainya ada di app.css (--cat-1 … --cat-6),
/// berbeda untuk mode terang & gelap, dan sudah divalidasi aman untuk buta warna.
/// </summary>
public static class CategoryPalette
{
    public static string Color(string category)
    {
        for (var i = 0; i < Categories.Expense.Count && i < 6; i++)
        {
            if (Categories.Expense[i] == category) return $"var(--cat-{i + 1})";
        }
        return "var(--cat-other)"; // "Lainnya" & kategori tak dikenal: abu-abu netral
    }
}
