using System.Collections.Frozen;

namespace MorseHuffman.Core.Huffman;

public sealed class HuffmanCodebook
{
    internal HuffmanCodebook(IEnumerable<KeyValuePair<char, string>> codes)
    {
        ArgumentNullException.ThrowIfNull(codes);
        _codes = codes.ToFrozenDictionary(static pair => pair.Key, static pair => pair.Value);
    }

    private readonly FrozenDictionary<char, string> _codes;

    public IReadOnlyDictionary<char, string> Codes => _codes;

    public string GetCode(char symbol) =>
        _codes.TryGetValue(symbol, out string? code)
            ? code
            : throw new ArgumentException($"Symbol '{symbol}' is not in the codebook.", nameof(symbol));

    public int GetCodeLength(char symbol) => GetCode(symbol).Length;
}
