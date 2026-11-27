using DompetKu.Core.Services;

namespace DompetKu.Core.Tests;

public class ChartMathTests
{
    [Theory]
    [InlineData(0, 1)]
    [InlineData(-5, 1)]
    [InlineData(7, 10)]
    [InlineData(1_000, 1_000)]
    [InlineData(1_200, 2_000)]
    [InlineData(2_300, 2_500)]
    [InlineData(3_700_000, 5_000_000)]
    [InlineData(8_500_000, 10_000_000)]
    public void NiceMax_RoundsUpToReadableValue(decimal max, decimal expected) =>
        Assert.Equal(expected, ChartMath.NiceMax(max));

    [Theory]
    [InlineData(50, 200, 25)]
    [InlineData(300, 200, 100)]   // dibatasi 100
    [InlineData(-10, 200, 0)]     // dibatasi 0
    [InlineData(10, 0, 0)]
    public void Percent_IsClampedBetweenZeroAndHundred(decimal value, decimal max, decimal expected) =>
        Assert.Equal(expected, ChartMath.Percent(value, max));
}
