using DompetKu.Core.Services;

namespace DompetKu.Core.Tests;

public class FormattingTests
{
    [Theory]
    [InlineData(0, "Rp 0")]
    [InlineData(999, "Rp 999")]
    [InlineData(1_500_000, "Rp 1.500.000")]
    [InlineData(-25_000, "-Rp 25.000")]
    [InlineData(1234.5, "Rp 1.235")]
    public void Rupiah_FormatsWithDotSeparator(decimal amount, string expected) =>
        Assert.Equal(expected, Formatting.Rupiah(amount));

    [Theory]
    [InlineData(0, "0")]
    [InlineData(750, "750")]
    [InlineData(950_000, "950 rb")]
    [InlineData(1_250, "1,3 rb")]
    [InlineData(8_500_000, "8,5 jt")]
    [InlineData(10_000_000, "10 jt")]
    [InlineData(2_000_000_000, "2 M")]
    [InlineData(-1_500_000, "-1,5 jt")]
    public void Compact_ShortensLargeNumbers(decimal amount, string expected) =>
        Assert.Equal(expected, Formatting.Compact(amount));

    [Fact]
    public void Thousands_AddsDotSeparator() =>
        Assert.Equal("12.345.678", Formatting.Thousands(12_345_678));

    [Fact]
    public void LongDate_IncludesIndonesianDayName() =>
        Assert.Equal("Jumat, 27 November 2026", Formatting.LongDate(new DateOnly(2026, 11, 27)));

    [Theory]
    [InlineData(57.25, "57,3%")]
    [InlineData(48, "48%")]
    [InlineData(0.04, "0%")]
    [InlineData(150, "150%")]
    public void Percent_UsesCommaDecimal(decimal value, string expected) =>
        Assert.Equal(expected, Formatting.Percent(value));

    [Theory]
    [InlineData(12.5, "+12,5%")]
    [InlineData(-3, "-3%")]
    [InlineData(0, "0%")]
    public void SignedPercent_AddsSign(decimal value, string expected) =>
        Assert.Equal(expected, Formatting.SignedPercent(value));

    [Fact]
    public void MonthName_ReturnsIndonesianName() =>
        Assert.Equal("November", Formatting.MonthName(11));

    [Theory]
    [InlineData(0)]
    [InlineData(13)]
    public void MonthName_OutOfRange_Throws(int month) =>
        Assert.Throws<ArgumentOutOfRangeException>(() => Formatting.MonthName(month));

    [Fact]
    public void ShortDate_FormatsCorrectly() =>
        Assert.Equal("05 Nov 2026", Formatting.ShortDate(new DateOnly(2026, 11, 5)));
}
