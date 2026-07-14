using MorseHuffman.Core.Morse;

namespace MorseHuffman.Core.Tests.Morse;

public sealed class MorseAlphabetTests
{
    [Fact]
    public void AlphabetContainsRequiredSymbolGroups()
    {
        Assert.Equal(26, MorseAlphabet.EncodeMap.Keys.Count(static symbol => symbol is >= 'A' and <= 'Z'));
        Assert.Equal(10, MorseAlphabet.EncodeMap.Keys.Count(static symbol => char.IsDigit(symbol)));
        Assert.Equal(18, MorseAlphabet.EncodeMap.Keys.Count(static symbol => !char.IsLetterOrDigit(symbol)));
    }

    [Fact]
    public void CodesAreUniqueAndMapsAreInverses()
    {
        Assert.Equal(MorseAlphabet.EncodeMap.Count, MorseAlphabet.DecodeMap.Count);
        Assert.Equal(MorseAlphabet.EncodeMap.Count, MorseAlphabet.EncodeMap.Values.Distinct(StringComparer.Ordinal).Count());
        foreach ((char symbol, string code) in MorseAlphabet.EncodeMap)
        {
            Assert.All(code, static mark => Assert.True(mark is '.' or '-'));
            Assert.True(MorseAlphabet.TryDecode(code, out char decoded));
            Assert.Equal(symbol, decoded);
        }
    }

    [Fact]
    public void LookupNormalizesLettersToUppercase()
    {
        Assert.True(MorseAlphabet.TryEncode('a', out string code));
        Assert.Equal(".-", code);
    }
}
