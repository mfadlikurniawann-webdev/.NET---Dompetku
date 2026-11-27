namespace DompetKu.Core.Services;

/// <summary>Perhitungan skala sumbu grafik.</summary>
public static class ChartMath
{
    /// <summary>
    /// Batas atas sumbu yang "enak dibaca": 1, 2, 2.5, 5, atau 10 × 10ⁿ.
    /// Contoh: 3.700.000 -> 5.000.000.
    /// </summary>
    public static decimal NiceMax(decimal max)
    {
        if (max <= 0) return 1;

        var magnitude = (decimal)Math.Pow(10, Math.Floor(Math.Log10((double)max)));
        var fraction = max / magnitude;
        var nice = fraction switch
        {
            <= 1 => 1m,
            <= 2 => 2m,
            <= 2.5m => 2.5m,
            <= 5 => 5m,
            _ => 10m
        };
        return nice * magnitude;
    }

    /// <summary>Posisi nilai sebagai persen (0–100) dari skala.</summary>
    public static decimal Percent(decimal value, decimal scaleMax) =>
        scaleMax <= 0 ? 0 : Math.Clamp(Math.Round(value / scaleMax * 100, 2), 0, 100);
}
