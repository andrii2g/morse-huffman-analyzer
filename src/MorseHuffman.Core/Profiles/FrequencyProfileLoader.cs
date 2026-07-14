using System.Text.Json;

namespace MorseHuffman.Core.Profiles;

public static class FrequencyProfileLoader
{
    public static FrequencyProfile Load(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        if (json.Length == 0)
        {
            throw new ArgumentException("Profile JSON cannot be empty.", nameof(json));
        }

        FrequencyProfileDocument document;
        try
        {
            document = JsonSerializer.Deserialize(
                json,
                FrequencyProfileJsonContext.Default.FrequencyProfileDocument)
                ?? throw new ArgumentException("Profile JSON must contain an object.", nameof(json));
        }
        catch (JsonException exception)
        {
            throw new ArgumentException("Profile JSON is malformed.", nameof(json), exception);
        }

        ValidateHeader(document, json);
        List<FrequencyProfileSymbol> symbols = [];
        HashSet<char> seen = [];
        foreach (FrequencyProfileSymbolDocument item in document.Symbols!)
        {
            if (item.Symbol is null || item.Symbol.Length != 1)
            {
                throw new ArgumentException("Each profile symbol must contain one A-Z character.", nameof(json));
            }

            char symbol = char.ToUpperInvariant(item.Symbol[0]);
            if (symbol is < 'A' or > 'Z' || !seen.Add(symbol))
            {
                throw new ArgumentException("Profile symbols must be unique A-Z values.", nameof(json));
            }

            long weight = document.Unit == "percent"
                ? ConvertPercent(item.Frequency, json)
                : ConvertWeight(item.Frequency, json);
            symbols.Add(new FrequencyProfileSymbol(symbol, weight));
        }

        return new FrequencyProfile(
            document.Id!,
            document.Name!,
            document.Description,
            document.Source,
            document.Unit!,
            symbols);
    }

    private static void ValidateHeader(FrequencyProfileDocument document, string json)
    {
        if (string.IsNullOrWhiteSpace(document.Id) || string.IsNullOrWhiteSpace(document.Name))
        {
            throw new ArgumentException("Profile id and name are required.", nameof(json));
        }

        if (document.Unit is not "percent" and not "weight")
        {
            throw new ArgumentException("Profile unit must be 'percent' or 'weight'.", nameof(json));
        }

        if (document.Symbols is null || document.Symbols.Count < 2)
        {
            throw new ArgumentException("A profile requires at least two symbols.", nameof(json));
        }
    }

    private static long ConvertPercent(JsonElement frequency, string json)
    {
        if (frequency.ValueKind != JsonValueKind.Number ||
            !frequency.TryGetDouble(out double value) ||
            !double.IsFinite(value) ||
            value <= 0)
        {
            throw new ArgumentException("Percent frequencies must be finite positive numbers.", nameof(json));
        }

        double scaled = value * 100;
        double rounded = Math.Round(scaled, MidpointRounding.AwayFromZero);
        if (!double.IsFinite(scaled) || rounded < 1)
        {
            throw new ArgumentException("Percent frequency cannot be represented as a positive weight.", nameof(json));
        }

        try
        {
            return checked((long)rounded);
        }
        catch (OverflowException exception)
        {
            throw new ArgumentException("Percent frequency exceeds the supported weight range.", nameof(json), exception);
        }
    }

    private static long ConvertWeight(JsonElement frequency, string json)
    {
        if (frequency.ValueKind != JsonValueKind.Number ||
            !frequency.TryGetInt64(out long value) ||
            value <= 0)
        {
            throw new ArgumentException("Weight frequencies must be positive 64-bit integers.", nameof(json));
        }

        return value;
    }
}
