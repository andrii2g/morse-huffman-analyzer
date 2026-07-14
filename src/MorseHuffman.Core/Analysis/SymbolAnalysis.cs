namespace MorseHuffman.Core.Analysis;

public sealed record SymbolAnalysis(
    char Symbol,
    long Weight,
    double Probability,
    string MorseCode,
    int MorseMarkCount,
    int MorseIntrinsicTimingUnits,
    string HuffmanCode,
    int HuffmanBitLength);
