namespace MorseHuffman.Core.Analysis;

public sealed record EncodingMetrics(
    double EntropyBitsPerSymbol,
    double AverageHuffmanBitsPerSymbol,
    double AverageMorseMarksPerSymbol,
    double AverageMorseTimingUnitsPerSymbol,
    int FixedWidthBitsPerSymbol,
    double HuffmanEfficiency,
    double HuffmanRedundancyBitsPerSymbol,
    double HuffmanSavingsVsFixedWidth,
    double MorseMarkOverheadVsHuffman);
