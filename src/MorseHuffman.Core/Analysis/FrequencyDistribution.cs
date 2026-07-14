using System.Collections.Frozen;

namespace MorseHuffman.Core.Analysis;

public sealed class FrequencyDistribution
{
    private readonly FrozenDictionary<char, long> _counts;

    public FrequencyDistribution(IEnumerable<KeyValuePair<char, long>> counts)
    {
        ArgumentNullException.ThrowIfNull(counts);
        Dictionary<char, long> validated = [];
        long total = 0;

        foreach ((char symbol, long count) in counts.OrderBy(static item => item.Key))
        {
            if (symbol is < 'A' or > 'Z')
            {
                throw new ArgumentException("Distribution symbols must be uppercase A-Z.", nameof(counts));
            }

            if (count <= 0)
            {
                throw new ArgumentException("Distribution counts must be positive.", nameof(counts));
            }

            if (!validated.TryAdd(symbol, count))
            {
                throw new ArgumentException($"Duplicate distribution symbol '{symbol}'.", nameof(counts));
            }

            total = checked(total + count);
        }

        if (validated.Count == 0)
        {
            throw new ArgumentException("A distribution must contain at least one symbol.", nameof(counts));
        }

        _counts = validated.ToFrozenDictionary();
        TotalCount = total;
    }

    public IReadOnlyDictionary<char, long> Counts => _counts;

    public long TotalCount { get; }

    public int DistinctSymbolCount => _counts.Count;

    public double GetProbability(char symbol)
    {
        if (!_counts.TryGetValue(symbol, out long count))
        {
            throw new ArgumentException($"Symbol '{symbol}' is not in the distribution.", nameof(symbol));
        }

        return (double)count / TotalCount;
    }
}
