using MorseHuffman.Core.Morse;

namespace MorseHuffman.Core.Tests.Morse;

public sealed class MorseCodecEncodeTests
{
    private readonly MorseCodec _codec = new();

    [Theory]
    [InlineData("", "")]
    [InlineData(" \t\r\n ", "")]
    [InlineData("SOS", "... --- ...")]
    [InlineData("Hello world", ".... . .-.. .-.. --- / .-- --- .-. .-.. -..")]
    [InlineData("  A\t\r\n B  ", ".- / -...")]
    [InlineData("123", ".---- ..--- ...--")]
    public void EncodeProducesCanonicalOutput(string input, string expected)
    {
        MorseEncodeResult result = _codec.Encode(input);
        Assert.True(result.Success);
        Assert.Equal(expected, result.Morse);
    }

    [Fact]
    public void ErrorRecordsOriginalCharacterIndex()
    {
        MorseEncodeResult result = _codec.Encode("A#B");
        MorseEncodeError error = Assert.Single(result.Errors);
        Assert.Equal(1, error.CharacterIndex);
        Assert.Equal('#', error.Character);
        Assert.Equal(".- -...", result.Morse);
    }

    [Fact]
    public void SkipOmitsUnsupportedCharacterWithoutDuplicateBoundaries()
    {
        MorseEncodeResult result = _codec.Encode("A # B", UnknownSymbolBehavior.Skip);
        Assert.Equal(".- / -...", result.Morse);
        Assert.Equal(1, result.SkippedSymbolCount);
    }

    [Fact]
    public void QuestionMarkReplacesUnsupportedCharacter()
    {
        MorseEncodeResult result = _codec.Encode("A#", UnknownSymbolBehavior.QuestionMark);
        Assert.Equal(".- ..--..", result.Morse);
        Assert.Equal(1, result.ReplacedSymbolCount);
    }

    [Fact]
    public void NullInputThrows() => Assert.Throws<ArgumentNullException>(() => _codec.Encode(null!));
}
