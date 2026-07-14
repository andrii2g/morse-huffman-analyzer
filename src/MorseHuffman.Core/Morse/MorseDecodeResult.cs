namespace MorseHuffman.Core.Morse;

public sealed record MorseDecodeResult(
    string Text,
    IReadOnlyList<MorseDecodeError> Errors,
    int SkippedTokenCount,
    int ReplacedTokenCount)
{
    public bool Success => Errors.Count == 0;
}
