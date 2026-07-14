namespace MorseHuffman.Core.Analysis;

public sealed record TextStatistics(
    long OriginalCharacterCount,
    long AnalyzedLetterCount,
    long WordCount,
    long IgnoredCharacterCount);
