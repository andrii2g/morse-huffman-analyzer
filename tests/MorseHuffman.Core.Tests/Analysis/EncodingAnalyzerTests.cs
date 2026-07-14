using MorseHuffman.Core.Analysis;
using MorseHuffman.Core.Profiles;
using MorseHuffman.Core.Text;

namespace MorseHuffman.Core.Tests.Analysis;

public sealed class EncodingAnalyzerTests
{
    [Fact]
    public void EqualTwoSymbolDistributionHasOneBitEntropyAndLength()
    {
        FrequencyProfile profile = new("equal", "Equal", null, null, "weight", [new('A', 1), new('B', 1)]);
        AnalysisResult result = new EncodingAnalyzer().Analyze(AnalysisRequest.ForProfile(profile, "test"));
        Assert.Equal(1, result.Metrics.EntropyBitsPerSymbol, 12);
        Assert.Equal(1, result.Metrics.AverageHuffmanBitsPerSymbol, 12);
        Assert.Equal(1, result.Metrics.HuffmanEfficiency, 12);
    }

    [Fact]
    public void EnglishProfileHasTwentySixRowsAndFiveBitFixedWidth()
    {
        AnalysisResult result = new EncodingAnalyzer().Analyze(
            AnalysisRequest.ForProfile(BuiltInFrequencyProfiles.English, "english"));
        Assert.Equal(26, result.Symbols.Count);
        Assert.Equal(5, result.Metrics.FixedWidthBitsPerSymbol);
        Assert.Null(result.MessageMetrics);
        Assert.Equal(1, result.Symbols.Sum(static row => row.Probability), 12);
        Assert.InRange(
            result.Metrics.AverageHuffmanBitsPerSymbol - result.Metrics.EntropyBitsPerSymbol,
            -1e-12,
            1);
    }

    [Fact]
    public void SingleSymbolUsesDefinedOneBitFixedWidth()
    {
        TextInputSummary summary = AnalysisTextNormalizer.Normalize("AAAA");
        AnalysisResult result = new EncodingAnalyzer().Analyze(AnalysisRequest.ForCorpus(summary, "test"));
        Assert.Equal(0, result.Metrics.EntropyBitsPerSymbol);
        Assert.Equal(1, result.Metrics.AverageHuffmanBitsPerSymbol);
        Assert.Equal(1, result.Metrics.FixedWidthBitsPerSymbol);
    }

    [Fact]
    public void ObservationsAreDeterministic()
    {
        AnalysisRequest request = AnalysisRequest.ForProfile(BuiltInFrequencyProfiles.English, "english");
        EncodingAnalyzer analyzer = new();
        Assert.Equal(analyzer.Analyze(request).Observations, analyzer.Analyze(request).Observations);
    }
}
