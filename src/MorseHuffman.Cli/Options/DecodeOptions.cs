using MorseHuffman.Core.Morse;

namespace MorseHuffman.Cli.Options;

internal sealed record DecodeOptions(
    string? Text,
    FileInfo? Input,
    FileInfo? Output,
    UnknownSymbolBehavior UnknownBehavior);
