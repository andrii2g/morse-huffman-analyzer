using MorseHuffman.Core.Analysis;
using MorseHuffman.Core.Huffman;

namespace MorseHuffman.Core.Tests.Huffman;

public sealed class HuffmanCodebookBuilderTests
{
    [Fact]
    public void KnownDistributionHasExpectedWeightedPathLength()
    {
        FrequencyDistribution distribution = new([
            new('A', 45), new('B', 13), new('C', 12),
            new('D', 16), new('E', 9), new('F', 5)
        ]);
        HuffmanCodebook codebook = new HuffmanCodebookBuilder().Build(distribution);
        long cost = distribution.Counts.Sum(pair => pair.Value * codebook.GetCodeLength(pair.Key));
        Assert.Equal(224, cost);
    }

    [Fact]
    public void EqualWeightsAreDeterministicAcrossInsertionOrders()
    {
        FrequencyDistribution first = new([new('D', 1), new('A', 1), new('C', 1), new('B', 1)]);
        FrequencyDistribution second = new([new('B', 1), new('C', 1), new('A', 1), new('D', 1)]);
        HuffmanCodebookBuilder builder = new();
        Assert.Equal(
            builder.Build(first).Codes.OrderBy(static pair => pair.Key),
            builder.Build(second).Codes.OrderBy(static pair => pair.Key));
    }

    [Fact]
    public void SingleSymbolUsesZeroCode()
    {
        HuffmanCodebook codebook = new HuffmanCodebookBuilder().Build(new FrequencyDistribution([new('A', 5)]));
        Assert.Equal("0", codebook.GetCode('A'));
    }

    [Fact]
    public void NullDistributionIsRejected() =>
        Assert.Throws<ArgumentNullException>(() => new HuffmanCodebookBuilder().Build(null!));
}
