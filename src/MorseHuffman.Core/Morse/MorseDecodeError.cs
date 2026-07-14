namespace MorseHuffman.Core.Morse;

public sealed record MorseDecodeError(int TokenIndex, string Token, string Message);
