using System.Collections.ObjectModel;
using System.Text;

namespace MorseHuffman.Core.Text;

public static class AnalysisTextNormalizer
{
    public static TextInputSummary Normalize(string text)
    {
        ArgumentNullException.ThrowIfNull(text);

        StringBuilder letters = new();
        StringBuilder word = new();
        List<string> words = [];
        long ignored = 0;

        foreach (char character in text)
        {
            char normalized = char.ToUpperInvariant(character);
            if (normalized is >= 'A' and <= 'Z')
            {
                letters.Append(normalized);
                word.Append(normalized);
                continue;
            }

            FlushWord(word, words);
            if (!char.IsWhiteSpace(character))
            {
                ignored = checked(ignored + 1);
            }
        }

        FlushWord(word, words);
        if (letters.Length == 0)
        {
            throw new ArgumentException("Input contains no analyzable A-Z letters.", nameof(text));
        }

        return new TextInputSummary(
            letters.ToString(),
            new ReadOnlyCollection<string>(words),
            text.Length,
            letters.Length,
            words.Count,
            ignored);
    }

    private static void FlushWord(StringBuilder word, List<string> words)
    {
        if (word.Length == 0)
        {
            return;
        }

        words.Add(word.ToString());
        word.Clear();
    }
}
