namespace MorseHuffman.Core.Morse;

public static class MorseTiming
{
    public const int DotUnits = 1;
    public const int DashUnits = 3;
    public const int IntraCharacterGapUnits = 1;
    public const int CharacterGapUnits = 3;
    public const int WordGapUnits = 7;

    public static int GetMarkCount(string morseCode)
    {
        ValidateCode(morseCode);
        return morseCode.Length;
    }

    public static int GetIntrinsicTimingUnits(string morseCode)
    {
        ValidateCode(morseCode);
        int units = checked((morseCode.Length - 1) * IntraCharacterGapUnits);
        foreach (char mark in morseCode)
        {
            units = checked(units + (mark == '.' ? DotUnits : DashUnits));
        }

        return units;
    }

    public static long GetMessageTimingUnits(IReadOnlyList<string> words)
    {
        ArgumentNullException.ThrowIfNull(words);
        long units = 0;
        for (int wordIndex = 0; wordIndex < words.Count; wordIndex++)
        {
            string word = words[wordIndex] ?? throw new ArgumentException("Words cannot contain null.", nameof(words));
            if (word.Length == 0)
            {
                throw new ArgumentException("Words cannot be empty.", nameof(words));
            }

            if (wordIndex > 0)
            {
                units = checked(units + WordGapUnits);
            }

            for (int characterIndex = 0; characterIndex < word.Length; characterIndex++)
            {
                if (characterIndex > 0)
                {
                    units = checked(units + CharacterGapUnits);
                }

                if (!MorseAlphabet.TryEncode(word[characterIndex], out string code))
                {
                    throw new ArgumentException($"Unsupported symbol '{word[characterIndex]}'.", nameof(words));
                }

                units = checked(units + GetIntrinsicTimingUnits(code));
            }
        }

        return units;
    }

    private static void ValidateCode(string morseCode)
    {
        ArgumentNullException.ThrowIfNull(morseCode);
        if (morseCode.Length == 0 || morseCode.Any(mark => mark is not '.' and not '-'))
        {
            throw new ArgumentException("A Morse code must contain only dots and dashes.", nameof(morseCode));
        }
    }
}
