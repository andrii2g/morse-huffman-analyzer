using System.Collections.ObjectModel;
using System.Text;

namespace MorseHuffman.Core.Morse;

public sealed class MorseCodec
{
    public MorseEncodeResult Encode(
        string text,
        UnknownSymbolBehavior unknownSymbolBehavior = UnknownSymbolBehavior.Error)
    {
        ArgumentNullException.ThrowIfNull(text);
        ValidateBehavior(unknownSymbolBehavior);

        List<string> tokens = [];
        List<MorseEncodeError> errors = [];
        int skipped = 0;
        int replaced = 0;
        bool pendingBoundary = false;

        for (int index = 0; index < text.Length; index++)
        {
            char character = text[index];
            if (char.IsWhiteSpace(character))
            {
                pendingBoundary = tokens.Count > 0;
                continue;
            }

            char normalized = char.ToUpperInvariant(character);
            if (!MorseAlphabet.TryEncode(normalized, out string code))
            {
                HandleUnknownEncode(character, index, unknownSymbolBehavior, errors, ref skipped, ref replaced, out code);
                if (code.Length == 0)
                {
                    continue;
                }
            }

            if (pendingBoundary && tokens.Count > 0)
            {
                tokens.Add(MorseFormatting.WordSeparator.ToString());
            }

            tokens.Add(code);
            pendingBoundary = false;
        }

        return new MorseEncodeResult(
            string.Join(' ', tokens),
            new ReadOnlyCollection<MorseEncodeError>(errors),
            skipped,
            replaced);
    }

    public MorseDecodeResult Decode(
        string morse,
        UnknownSymbolBehavior unknownSymbolBehavior = UnknownSymbolBehavior.Error)
    {
        ArgumentNullException.ThrowIfNull(morse);
        ValidateBehavior(unknownSymbolBehavior);

        IReadOnlyList<string> tokens = Tokenize(morse);
        StringBuilder text = new();
        List<MorseDecodeError> errors = [];
        int skipped = 0;
        int replaced = 0;
        int? pendingSlashIndex = null;

        for (int index = 0; index < tokens.Count; index++)
        {
            string token = tokens[index];
            if (token == MorseFormatting.WordSeparator.ToString())
            {
                if (text.Length == 0 || pendingSlashIndex.HasValue)
                {
                    HandleMalformedSlash(index, unknownSymbolBehavior, errors, ref skipped, ref replaced);
                }
                else
                {
                    pendingSlashIndex = index;
                }

                continue;
            }

            char? decoded = DecodeToken(token, index, unknownSymbolBehavior, errors, ref skipped, ref replaced);
            if (!decoded.HasValue)
            {
                continue;
            }

            if (pendingSlashIndex.HasValue)
            {
                text.Append(' ');
                pendingSlashIndex = null;
            }

            text.Append(decoded.Value);
        }

        if (pendingSlashIndex.HasValue)
        {
            HandleMalformedSlash(pendingSlashIndex.Value, unknownSymbolBehavior, errors, ref skipped, ref replaced);
        }

        errors.Sort(static (left, right) => left.TokenIndex.CompareTo(right.TokenIndex));
        return new MorseDecodeResult(
            text.ToString(),
            new ReadOnlyCollection<MorseDecodeError>(errors),
            skipped,
            replaced);
    }

    private static void HandleUnknownEncode(
        char character,
        int index,
        UnknownSymbolBehavior behavior,
        List<MorseEncodeError> errors,
        ref int skipped,
        ref int replaced,
        out string code)
    {
        code = string.Empty;
        switch (behavior)
        {
            case UnknownSymbolBehavior.Error:
                errors.Add(new MorseEncodeError(index, character, $"Unsupported character at index {index}."));
                break;
            case UnknownSymbolBehavior.Skip:
                skipped = checked(skipped + 1);
                break;
            case UnknownSymbolBehavior.QuestionMark:
                _ = MorseAlphabet.TryEncode('?', out code);
                replaced = checked(replaced + 1);
                break;
        }
    }

    private static char? DecodeToken(
        string token,
        int index,
        UnknownSymbolBehavior behavior,
        List<MorseDecodeError> errors,
        ref int skipped,
        ref int replaced)
    {
        if (token.All(static mark => mark is '.' or '-') && MorseAlphabet.TryDecode(token, out char symbol))
        {
            return symbol;
        }

        switch (behavior)
        {
            case UnknownSymbolBehavior.Error:
                errors.Add(new MorseDecodeError(index, token, $"Invalid Morse token '{token}' at index {index}."));
                return null;
            case UnknownSymbolBehavior.Skip:
                skipped = checked(skipped + 1);
                return null;
            case UnknownSymbolBehavior.QuestionMark:
                replaced = checked(replaced + 1);
                return '?';
            default:
                throw new ArgumentOutOfRangeException(nameof(behavior));
        }
    }

    private static void HandleMalformedSlash(
        int index,
        UnknownSymbolBehavior behavior,
        List<MorseDecodeError> errors,
        ref int skipped,
        ref int replaced)
    {
        switch (behavior)
        {
            case UnknownSymbolBehavior.Error:
                errors.Add(new MorseDecodeError(index, "/", $"Malformed word separator at token index {index}."));
                break;
            case UnknownSymbolBehavior.Skip:
                skipped = checked(skipped + 1);
                break;
            case UnknownSymbolBehavior.QuestionMark:
                replaced = checked(replaced + 1);
                break;
        }
    }

    private static IReadOnlyList<string> Tokenize(string morse)
    {
        List<string> tokens = [];
        StringBuilder current = new();
        foreach (char character in morse)
        {
            if (char.IsWhiteSpace(character) || character == MorseFormatting.WordSeparator)
            {
                FlushToken(current, tokens);
                if (character == MorseFormatting.WordSeparator)
                {
                    tokens.Add(MorseFormatting.WordSeparator.ToString());
                }
            }
            else
            {
                current.Append(character);
            }
        }

        FlushToken(current, tokens);
        return tokens;
    }

    private static void FlushToken(StringBuilder current, List<string> tokens)
    {
        if (current.Length == 0)
        {
            return;
        }

        tokens.Add(current.ToString());
        current.Clear();
    }

    private static void ValidateBehavior(UnknownSymbolBehavior behavior)
    {
        if (!Enum.IsDefined(behavior))
        {
            throw new ArgumentException("Unknown symbol behavior is invalid.", nameof(behavior));
        }
    }
}
