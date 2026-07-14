using MorseHuffman.Core.Morse;

namespace MorseHuffman.Core.Tests.Morse;

public sealed class MorseCodecDecodeTests
{
    private readonly MorseCodec _codec = new();

    [Theory]
    [InlineData("", "")]
    [InlineData(" \t\r\n ", "")]
    [InlineData("... --- ...", "SOS")]
    [InlineData(".... ..   /    - .... . .-. .", "HI THERE")]
    [InlineData(".... ..\n/\n- .... . .-. .", "HI THERE")]
    public void DecodeAcceptsCanonicalAndArbitraryWhitespace(string input, string expected)
    {
        MorseDecodeResult result = _codec.Decode(input);
        Assert.True(result.Success);
        Assert.Equal(expected, result.Text);
    }

    [Theory]
    [InlineData("/ .-", "A", 0)]
    [InlineData(".- /", "A", 1)]
    [InlineData(".- // -...", "A B", 2)]
    public void MalformedSeparatorsErrorWithSpecifiedTokenIndex(string input, string text, int tokenIndex)
    {
        MorseDecodeResult result = _codec.Decode(input);
        Assert.Equal(text, result.Text);
        MorseDecodeError error = Assert.Single(result.Errors);
        Assert.Equal(tokenIndex, error.TokenIndex);
        Assert.Equal("/", error.Token);
    }

    [Theory]
    [InlineData(UnknownSymbolBehavior.Skip, 1, 0)]
    [InlineData(UnknownSymbolBehavior.QuestionMark, 0, 1)]
    public void MalformedSeparatorsRecoverWithoutExtraSpaces(
        UnknownSymbolBehavior behavior,
        int skipped,
        int replaced)
    {
        MorseDecodeResult result = _codec.Decode(".- // -...", behavior);
        Assert.True(result.Success);
        Assert.Equal("A B", result.Text);
        Assert.Equal(skipped, result.SkippedTokenCount);
        Assert.Equal(replaced, result.ReplacedTokenCount);
    }

    [Theory]
    [InlineData(UnknownSymbolBehavior.Error, "A", 1, 0, 0)]
    [InlineData(UnknownSymbolBehavior.Skip, "A", 0, 1, 0)]
    [InlineData(UnknownSymbolBehavior.QuestionMark, "A?", 0, 0, 1)]
    public void InvalidTokenUsesSelectedBehavior(
        UnknownSymbolBehavior behavior,
        string expected,
        int errors,
        int skipped,
        int replaced)
    {
        MorseDecodeResult result = _codec.Decode(".- xyz", behavior);
        Assert.Equal(expected, result.Text);
        Assert.Equal(errors, result.Errors.Count);
        Assert.Equal(skipped, result.SkippedTokenCount);
        Assert.Equal(replaced, result.ReplacedTokenCount);
    }

    [Fact]
    public void AllSupportedSymbolsRoundTrip()
    {
        char[] symbols = MorseAlphabet.EncodeMap.Keys.Order().ToArray();
        string encoded = string.Join(' ', symbols.Select(static symbol => MorseAlphabet.EncodeMap[symbol]));
        Assert.Equal(new string(symbols), _codec.Decode(encoded).Text);
    }
}
