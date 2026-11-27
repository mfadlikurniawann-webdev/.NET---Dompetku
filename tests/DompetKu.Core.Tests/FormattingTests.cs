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
