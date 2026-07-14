using MorseHuffman.Core.Analysis;
using MorseHuffman.Core.Huffman;

namespace MorseHuffman.Core.Tests.Huffman;

public sealed class HuffmanTreeValidatorTests
{
    [Fact]
    public void BuiltCodebookIsPrefixFree()
    {
        HuffmanCodebook codebook = new HuffmanCodebookBuilder().Build(
            new FrequencyDistribution([new('A', 5), new('B', 3), new('C', 2)]));
        Assert.True(HuffmanTreeValidator.IsPrefixFree(codebook.Codes));
    }

    [Fact]
    public void PrefixCollisionIsRejected()
    {
        IReadOnlyDictionary<char, string> codes = new Dictionary<char, string>
        {
            ['A'] = "0",
            ['B'] = "01"
        };
        Assert.False(HuffmanTreeValidator.IsPrefixFree(codes));
    }
}
