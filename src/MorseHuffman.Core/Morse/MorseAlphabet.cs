using System.Collections.Frozen;

namespace MorseHuffman.Core.Morse;

public static class MorseAlphabet
{
    private static readonly FrozenDictionary<char, string> Encoding = CreateEncoding();
    private static readonly FrozenDictionary<string, char> Decoding = CreateDecoding(Encoding);

    public static IReadOnlyDictionary<char, string> EncodeMap => Encoding;

    public static IReadOnlyDictionary<string, char> DecodeMap => Decoding;

    public static bool TryEncode(char symbol, out string code) =>
        Encoding.TryGetValue(char.ToUpperInvariant(symbol), out code!);

    public static bool TryDecode(string code, out char symbol)
    {
        ArgumentNullException.ThrowIfNull(code);
        return Decoding.TryGetValue(code, out symbol);
    }

    private static FrozenDictionary<char, string> CreateEncoding()
    {
        Dictionary<char, string> entries = new()
        {
            ['A'] = ".-",
            ['B'] = "-...",
            ['C'] = "-.-.",
            ['D'] = "-..",
            ['E'] = ".",
            ['F'] = "..-.",
            ['G'] = "--.",
            ['H'] = "....",
            ['I'] = "..",
            ['J'] = ".---",
            ['K'] = "-.-",
            ['L'] = ".-..",
            ['M'] = "--",
            ['N'] = "-.",
            ['O'] = "---",
            ['P'] = ".--.",
            ['Q'] = "--.-",
            ['R'] = ".-.",
            ['S'] = "...",
            ['T'] = "-",
            ['U'] = "..-",
            ['V'] = "...-",
            ['W'] = ".--",
            ['X'] = "-..-",
            ['Y'] = "-.--",
            ['Z'] = "--..",
            ['0'] = "-----",
            ['1'] = ".----",
            ['2'] = "..---",
            ['3'] = "...--",
            ['4'] = "....-",
            ['5'] = ".....",
            ['6'] = "-....",
            ['7'] = "--...",
            ['8'] = "---..",
            ['9'] = "----.",
            ['.'] = ".-.-.-",
            [','] = "--..--",
            ['?'] = "..--..",
            ['\''] = ".----.",
            ['!'] = "-.-.--",
            ['/'] = "-..-.",
            ['('] = "-.--.",
            [')'] = "-.--.-",
            ['&'] = ".-...",
            [':'] = "---...",
            [';'] = "-.-.-.",
            ['='] = "-...-",
            ['+'] = ".-.-.",
            ['-'] = "-....-",
            ['_'] = "..--.-",
            ['\"'] = ".-..-.",
            ['$'] = "...-..-",
            ['@'] = ".--.-."
        };

        return entries.ToFrozenDictionary();
    }

    private static FrozenDictionary<string, char> CreateDecoding(
        IReadOnlyDictionary<char, string> encoding)
    {
        Dictionary<string, char> decoding = new(StringComparer.Ordinal);
        foreach ((char symbol, string code) in encoding)
        {
            if (!decoding.TryAdd(code, symbol))
            {
                throw new InvalidOperationException($"Duplicate Morse code '{code}'.");
            }
        }

        return decoding.ToFrozenDictionary(StringComparer.Ordinal);
    }
}
