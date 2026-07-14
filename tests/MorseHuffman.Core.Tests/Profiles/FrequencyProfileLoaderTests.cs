using MorseHuffman.Core.Profiles;

namespace MorseHuffman.Core.Tests.Profiles;

public sealed class FrequencyProfileLoaderTests
{
    [Fact]
    public void BuiltInEnglishProfileContainsAllLettersAndExpectedTotal()
    {
        FrequencyProfile profile = BuiltInFrequencyProfiles.English;
        Assert.Equal(26, profile.Symbols.Count);
        Assert.Equal(9999, profile.TotalWeight);
        Assert.Equal(Enumerable.Range('A', 26).Select(static value => (char)value), profile.Symbols.Select(static item => item.Symbol));
    }

    [Fact]
    public void PercentValuesRoundAwayFromZero()
    {
        FrequencyProfile profile = FrequencyProfileLoader.Load(Profile("percent", "0.005", "1.234"));
        Assert.Equal(1, profile.Symbols[0].Weight);
        Assert.Equal(123, profile.Symbols[1].Weight);
    }

    [Fact]
    public void WeightValuesPreserveLargestValidTwoSymbolTotal()
    {
        string json = Profile("weight", (long.MaxValue - 1).ToString(), "1");
        FrequencyProfile profile = FrequencyProfileLoader.Load(json);
        Assert.Equal(long.MaxValue - 1, profile.Symbols[0].Weight);
        Assert.Equal(long.MaxValue, profile.TotalWeight);
    }

    [Theory]
    [InlineData("weight", "1.5", "1")]
    [InlineData("weight", "9223372036854775808", "1")]
    [InlineData("percent", "0.001", "1")]
    [InlineData("percent", "1e308", "1")]
    public void InvalidNumericValuesAreRejected(string unit, string first, string second) =>
        Assert.Throws<ArgumentException>(() => FrequencyProfileLoader.Load(Profile(unit, first, second)));

    [Fact]
    public void TotalWeightOverflowIsRejected() =>
        Assert.Throws<OverflowException>(() => FrequencyProfileLoader.Load(Profile("weight", long.MaxValue.ToString(), "1")));

    [Fact]
    public void DuplicateSymbolsAreRejected() =>
        Assert.Throws<ArgumentException>(() => FrequencyProfileLoader.Load(
            """
            {"id":"x","name":"x","unit":"weight","symbols":[{"symbol":"A","frequency":1},{"symbol":"a","frequency":2}]}
            """));

    private static string Profile(string unit, string first, string second) =>
        $$"""
        {"id":"x","name":"x","unit":"{{unit}}","symbols":[{"symbol":"A","frequency":{{first}}},{"symbol":"B","frequency":{{second}}}]}
        """;
}
