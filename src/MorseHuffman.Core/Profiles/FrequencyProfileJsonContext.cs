using System.Text.Json;
using System.Text.Json.Serialization;

namespace MorseHuffman.Core.Profiles;

internal sealed class FrequencyProfileDocument
{
    public string? Id { get; init; }
    public string? Name { get; init; }
    public string? Description { get; init; }
    public string? Source { get; init; }
    public string? Unit { get; init; }
    public List<FrequencyProfileSymbolDocument>? Symbols { get; init; }
}

internal sealed class FrequencyProfileSymbolDocument
{
    public string? Symbol { get; init; }
    public JsonElement Frequency { get; init; }
}

[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = false)]
[JsonSerializable(typeof(FrequencyProfileDocument))]
internal partial class FrequencyProfileJsonContext : JsonSerializerContext;
