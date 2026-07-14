using MorseHuffman.Core.Profiles;
using MorseHuffman.Core.Text;

namespace MorseHuffman.Core.Analysis;

public sealed class AnalysisRequest
{
    private AnalysisRequest(
        AnalysisMode mode,
        FrequencyDistribution distribution,
        TextInputSummary? text,
        FrequencyProfile? profile,
        string sourceName)
    {
        Mode = mode;
        Distribution = distribution;
        Text = text;
        Profile = profile;
        SourceName = sourceName;
    }

    public AnalysisMode Mode { get; }
    public FrequencyDistribution Distribution { get; }
    public TextInputSummary? Text { get; }
    public FrequencyProfile? Profile { get; }
    public string SourceName { get; }

    public static AnalysisRequest ForCorpus(TextInputSummary text, string sourceName)
    {
        ArgumentNullException.ThrowIfNull(text);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceName);
        return new AnalysisRequest(
            AnalysisMode.Corpus,
            FrequencyDistributionFactory.FromText(text),
            text,
            null,
            sourceName);
    }

    public static AnalysisRequest ForProfile(FrequencyProfile profile, string sourceName)
    {
        ArgumentNullException.ThrowIfNull(profile);
        ArgumentException.ThrowIfNullOrWhiteSpace(sourceName);
        return new AnalysisRequest(
            AnalysisMode.Profile,
            FrequencyDistributionFactory.FromProfile(profile),
            null,
            profile,
            sourceName);
    }
}
