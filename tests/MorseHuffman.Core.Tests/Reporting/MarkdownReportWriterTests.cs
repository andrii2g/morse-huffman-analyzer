using MorseHuffman.Core.Analysis;
using MorseHuffman.Core.Profiles;
using MorseHuffman.Core.Reporting;
using MorseHuffman.Core.Text;

namespace MorseHuffman.Core.Tests.Reporting;

public sealed class MarkdownReportWriterTests
{
    [Fact]
    public void ReportIsDeterministicLfOnlyAndEndsWithOneNewline()
    {
        AnalysisResult result = new EncodingAnalyzer().Analyze(
            AnalysisRequest.ForCorpus(AnalysisTextNormalizer.Normalize("ABBA"), "a|b"));
        MarkdownReportWriter writer = new();
        string first = writer.Write(result);
        string second = writer.Write(result);
        Assert.Equal(first, second);
        Assert.DoesNotContain('\r', first);
        Assert.EndsWith("\n", first);
        Assert.False(first.EndsWith("\n\n", StringComparison.Ordinal));
        Assert.Contains("a\\|b", first, StringComparison.Ordinal);
        Assert.DoesNotContain("timestamp", first, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void ObservationsSectionCanBeOmitted()
    {
        AnalysisResult result = new EncodingAnalyzer().Analyze(
            AnalysisRequest.ForProfile(BuiltInFrequencyProfiles.English, "english"));
        string report = new MarkdownReportWriter().Write(result, new MarkdownReportOptions(false, 2));
        Assert.DoesNotContain("## Observations", report, StringComparison.Ordinal);
        Assert.Contains("12.02%", report, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData(1)]
    [InlineData(9)]
    public void InvalidDecimalPlacesAreRejected(int decimals)
    {
        AnalysisResult result = new EncodingAnalyzer().Analyze(
            AnalysisRequest.ForProfile(BuiltInFrequencyProfiles.English, "english"));
        Assert.Throws<ArgumentException>(() =>
            new MarkdownReportWriter().Write(result, new MarkdownReportOptions(true, decimals)));
    }

    [Fact]
    public async Task GeneratedSampleMatchesGoldenFile()
    {
        string sampleDirectory = Path.Combine(AppContext.BaseDirectory, "samples");
        string input = await File.ReadAllTextAsync(
            Path.Combine(sampleDirectory, "sample.txt"),
            TestContext.Current.CancellationToken);
        string expected = (await File.ReadAllTextAsync(
                Path.Combine(sampleDirectory, "expected-report.md"),
                TestContext.Current.CancellationToken))
            .Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n');
        AnalysisResult result = new EncodingAnalyzer().Analyze(
            AnalysisRequest.ForCorpus(AnalysisTextNormalizer.Normalize(input), "samples/sample.txt"));
        string actual = new MarkdownReportWriter().Write(result);
        Assert.Equal(expected, actual);
    }
}
