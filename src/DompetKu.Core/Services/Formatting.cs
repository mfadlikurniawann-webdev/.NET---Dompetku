using System.Globalization;

namespace DompetKu.Core.Services;

/// <summary>
/// Format Rupiah & nama bulan tanpa bergantung pada data kultur "id-ID"
/// (di Blazor WebAssembly data kultur lengkap tidak selalu dimuat).
/// </summary>
public static class Formatting
{
    private static readonly string[] MonthNames =
    [
        "Januari", "Februari", "Maret", "April", "Mei", "Juni",
        "Juli", "Agustus", "September", "Oktober", "November", "Desember"
    ];

    public static string Rupiah(decimal amount)
    {
        var digits = Thousands(Math.Abs(amount));
        return amount < 0 ? $"-Rp {digits}" : $"Rp {digits}";
    }

    /// <summary>Angka bulat dengan pemisah ribuan titik: 1500000 -> "1.500.000".</summary>
    public static string Thousands(decimal amount) =>
        decimal.Round(amount, 0, MidpointRounding.AwayFromZero)
            .ToString("#,0", CultureInfo.InvariantCulture)
            .Replace(',', '.');

    /// <summary>Angka ringkas untuk ruang sempit: 8500000 -> "8,5 jt", 950000 -> "950 rb".</summary>
    public static string Compact(decimal amount)
    {
        var abs = Math.Abs(amount);
        var (value, suffix) = abs switch
        {
            >= 1_000_000_000_000 => (abs / 1_000_000_000_000, " T"),
            >= 1_000_000_000 => (abs / 1_000_000_000, " M"),
            >= 1_000_000 => (abs / 1_000_000, " jt"),
            >= 1_000 => (abs / 1_000, " rb"),
            _ => (abs, "")
        };
        var text = Math.Round(value, 1, MidpointRounding.AwayFromZero)
            .ToString("0.#", CultureInfo.InvariantCulture)
            .Replace('.', ',');
        return (amount < 0 ? "-" : "") + text + suffix;
    }

    public static string ShortMonthName(int month) => MonthName(month)[..3];

    public static string MonthYear(DateOnly date) => $"{MonthName(date.Month)} {date.Year}";

    private static readonly string[] DayNames = ["Minggu", "Senin", "Selasa", "Rabu", "Kamis", "Jumat", "Sabtu"];

    /// <summary>"Jumat, 27 November 2026"</summary>
    public static string LongDate(DateOnly date) =>
        $"{DayNames[(int)date.DayOfWeek]}, {date.Day} {MonthName(date.Month)} {date.Year}";

    /// <summary>Persen gaya Indonesia (koma desimal): 57.25 -> "57,3%".</summary>
    public static string Percent(decimal value) =>
        Math.Round(value, 1, MidpointRounding.AwayFromZero)
            .ToString("0.#", CultureInfo.InvariantCulture)
            .Replace('.', ',') + "%";

    /// <summary>"+12,5%" / "-3%" untuk badge perbandingan.</summary>
    public static string SignedPercent(decimal percent)
    {
        var text = Math.Abs(percent).ToString("0.#", CultureInfo.InvariantCulture).Replace('.', ',');
        return percent switch
        {
            > 0 => $"+{text}%",
            < 0 => $"-{text}%",
            _ => "0%"
        };
    }

    public static string MonthName(int month) =>
        month is >= 1 and <= 12
            ? MonthNames[month - 1]
            : throw new ArgumentOutOfRangeException(nameof(month));

    public static string ShortDate(DateOnly date) =>
        $"{date.Day:00} {ShortMonthName(date.Month)} {date.Year}";
}
