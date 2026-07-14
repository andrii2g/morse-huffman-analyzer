namespace MorseHuffman.Core.Text;

public sealed record TextInputSummary(
    string LetterStream,
    IReadOnlyList<string> Words,
    long OriginalCharacterCount,
    long AnalyzedLetterCount,
    long WordCount,
    long IgnoredCharacterCount);
