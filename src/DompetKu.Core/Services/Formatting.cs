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
        var digits = Math.Abs(decimal.Round(amount, 0, MidpointRounding.AwayFromZero))
            .ToString("#,0", CultureInfo.InvariantCulture)
            .Replace(',', '.');
        return amount < 0 ? $"-Rp {digits}" : $"Rp {digits}";
    }

    public static string MonthName(int month) =>
        month is >= 1 and <= 12
            ? MonthNames[month - 1]
            : throw new ArgumentOutOfRangeException(nameof(month));

    public static string ShortDate(DateOnly date) =>
        $"{date.Day:00} {MonthName(date.Month)[..3]} {date.Year}";
}
