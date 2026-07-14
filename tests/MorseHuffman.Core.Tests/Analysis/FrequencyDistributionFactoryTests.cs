using MorseHuffman.Core.Analysis;
using MorseHuffman.Core.Text;

namespace MorseHuffman.Core.Tests.Analysis;

public sealed class FrequencyDistributionFactoryTests
{
    [Fact]
    public void CorpusCountsAreExact()
    {
        TextInputSummary summary = AnalysisTextNormalizer.Normalize("Aa, b!");
        FrequencyDistribution distribution = FrequencyDistributionFactory.FromText(summary);
        Assert.Equal(3, distribution.TotalCount);
        Assert.Equal(2, distribution.Counts['A']);
        Assert.Equal(1, distribution.Counts['B']);
        Assert.Equal(2, summary.IgnoredCharacterCount);
        Assert.Equal(["AA", "B"], summary.Words);
    }

    [Fact]
    public void ProbabilitiesSumToOne()
    {
        FrequencyDistribution distribution = new([new('A', 2), new('B', 3)]);
        Assert.Equal(1, distribution.Counts.Keys.Sum(distribution.GetProbability), 12);
    }

    [Theory]
    [InlineData('a', 1)]
    [InlineData('A', 0)]
    [InlineData('A', -1)]
    public void InvalidDomainValuesAreRejected(char symbol, long count) =>
        Assert.Throws<ArgumentException>(() => new FrequencyDistribution([new(symbol, count)]));

    [Fact]
    public void TotalUsesCheckedArithmetic() =>
        Assert.Throws<OverflowException>(() => new FrequencyDistribution([new('A', long.MaxValue), new('B', 1)]));
}
