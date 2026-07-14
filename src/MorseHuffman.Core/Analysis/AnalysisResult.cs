using MorseHuffman.Core.Huffman;
using MorseHuffman.Core.Profiles;

namespace MorseHuffman.Core.Analysis;

public sealed record AnalysisResult(
    AnalysisMode Mode,
    string SourceName,
    FrequencyProfile? Profile,
    TextStatistics? TextStatistics,
    FrequencyDistribution Distribution,
    HuffmanCodebook Codebook,
    IReadOnlyList<SymbolAnalysis> Symbols,
    EncodingMetrics Metrics,
    MorseMessageMetrics? MessageMetrics,
    IReadOnlyList<string> Observations);
