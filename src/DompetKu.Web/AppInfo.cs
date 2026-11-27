namespace DompetKu.Web;

public sealed record MenuItem(string Href, string Label, string ShortLabel, string Icon);

/// <summary>Konstanta aplikasi yang dipakai di beberapa tempat.</summary>
public static class AppInfo
{
    public const string RepoUrl = "https://github.com/mfadlikurniawann-webdev/.NET---Dompetku";

    public static readonly IReadOnlyList<MenuItem> Menu =
    [
        new("dashboard", "Dasbor", "Dasbor", "dashboard"),
        new("transaksi", "Transaksi", "Transaksi", "list"),
        new("anggaran", "Anggaran", "Anggaran", "target"),
        new("laporan", "Laporan", "Laporan", "chart")
    ];
}
