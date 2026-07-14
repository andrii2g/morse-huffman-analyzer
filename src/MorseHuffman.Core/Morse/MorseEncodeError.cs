namespace MorseHuffman.Core.Morse;

public sealed record MorseEncodeError(int CharacterIndex, char Character, string Message);
