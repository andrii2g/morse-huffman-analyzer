using MorseHuffman.Core.Analysis;
using MorseHuffman.Core.Text;

namespace MorseHuffman.Core.Tests.Analysis;

public sealed class MorseMessageMetricsTests
{
    [Fact]
    public void CorpusTotalsMatchIndependentCalculations()
    {
        TextInputSummary summary = AnalysisTextNormalizer.Normalize("E E");
        AnalysisResult result = new EncodingAnalyzer().Analyze(AnalysisRequest.ForCorpus(summary, "test"));
        MorseMessageMetrics metrics = Assert.IsType<MorseMessageMetrics>(result.MessageMetrics);
        Assert.Equal(2, metrics.LetterCount);
        Assert.Equal(2, metrics.WordCount);
        Assert.Equal(2, metrics.MorseMarkCount);
        Assert.Equal(9, metrics.MorseTimingUnits);
        Assert.Equal(2, metrics.HuffmanPayloadBits);
        Assert.Equal(2, metrics.FixedWidthPayloadBits);
    }

    [Fact]
    public void PunctuationSeparatesAnalysisWords()
    {
        TextInputSummary summary = AnalysisTextNormalizer.Normalize("A1B");
        Assert.Equal(["A", "B"], summary.Words);
        Assert.Equal("AB", summary.LetterStream);
        Assert.Equal(1, summary.IgnoredCharacterCount);
    }
}
