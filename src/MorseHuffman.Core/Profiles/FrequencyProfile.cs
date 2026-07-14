using System.Collections.ObjectModel;

namespace MorseHuffman.Core.Profiles;

public sealed class FrequencyProfile
{
    public FrequencyProfile(
        string id,
        string name,
        string? description,
        string? source,
        string unit,
        IEnumerable<FrequencyProfileSymbol> symbols)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(unit);
        ArgumentNullException.ThrowIfNull(symbols);

        if (unit is not "percent" and not "weight")
        {
            throw new ArgumentException("Profile unit must be 'percent' or 'weight'.", nameof(unit));
        }

        List<FrequencyProfileSymbol> validated = [];
        HashSet<char> seen = [];
        long total = 0;
        foreach (FrequencyProfileSymbol item in symbols)
        {
            char symbol = char.ToUpperInvariant(item.Symbol);
            if (symbol is < 'A' or > 'Z' || item.Weight <= 0 || !seen.Add(symbol))
            {
                throw new ArgumentException("Profile symbols must be unique A-Z values with positive weights.", nameof(symbols));
            }

            validated.Add(new FrequencyProfileSymbol(symbol, item.Weight));
            total = checked(total + item.Weight);
        }

        if (validated.Count < 2)
        {
            throw new ArgumentException("A profile must contain at least two symbols.", nameof(symbols));
        }

        Id = id;
        Name = name;
        Description = description;
        Source = source;
        Unit = unit;
        Symbols = new ReadOnlyCollection<FrequencyProfileSymbol>(validated);
        TotalWeight = total;
    }

    public string Id { get; }
    public string Name { get; }
    public string? Description { get; }
    public string? Source { get; }
    public string Unit { get; }
    public IReadOnlyList<FrequencyProfileSymbol> Symbols { get; }
    public long TotalWeight { get; }
}
