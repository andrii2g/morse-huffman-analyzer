using MorseHuffman.Core.Morse;

namespace MorseHuffman.Core.Tests.Morse;

public sealed class MorseTimingTests
{
    [Theory]
    [InlineData(".", 1)]
    [InlineData("-", 3)]
    [InlineData(".-", 5)]
    [InlineData("...", 5)]
    [InlineData("---", 11)]
    public void IntrinsicTimingMatchesStandardModel(string code, int expected) =>
        Assert.Equal(expected, MorseTiming.GetIntrinsicTimingUnits(code));

    [Theory]
    [InlineData("EE", 5)]
    [InlineData("SOS", 27)]
    public void MessageTimingHasNoTrailingGap(string word, long expected) =>
        Assert.Equal(expected, MorseTiming.GetMessageTimingUnits([word]));

    [Fact]
    public void WordGapIsSevenUnits() =>
        Assert.Equal(9, MorseTiming.GetMessageTimingUnits(["E", "E"]));
}
