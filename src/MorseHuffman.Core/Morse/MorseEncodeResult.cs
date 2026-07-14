namespace MorseHuffman.Core.Morse;

public sealed record MorseEncodeResult(
    string Morse,
    IReadOnlyList<MorseEncodeError> Errors,
    int SkippedSymbolCount,
    int ReplacedSymbolCount)
{
    public bool Success => Errors.Count == 0;
}
