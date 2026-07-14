namespace MorseHuffman.Core.Analysis;

public sealed record MorseMessageMetrics(
    long LetterCount,
    long WordCount,
    long MorseMarkCount,
    long MorseTimingUnits,
    long HuffmanPayloadBits,
    long FixedWidthPayloadBits);
