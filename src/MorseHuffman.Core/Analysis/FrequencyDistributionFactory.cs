using MorseHuffman.Core.Profiles;
using MorseHuffman.Core.Text;

namespace MorseHuffman.Core.Analysis;

public static class FrequencyDistributionFactory
{
    public static FrequencyDistribution FromText(TextInputSummary summary)
    {
        ArgumentNullException.ThrowIfNull(summary);
        Dictionary<char, long> counts = [];
        foreach (char symbol in summary.LetterStream)
        {
            counts[symbol] = checked(counts.GetValueOrDefault(symbol) + 1);
        }

        return new FrequencyDistribution(counts);
    }

    public static FrequencyDistribution FromProfile(FrequencyProfile profile)
    {
        ArgumentNullException.ThrowIfNull(profile);
        return new FrequencyDistribution(
            profile.Symbols.Select(static symbol =>
                new KeyValuePair<char, long>(symbol.Symbol, symbol.Weight)));
    }
}
