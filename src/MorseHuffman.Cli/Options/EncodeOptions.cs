using MorseHuffman.Core.Morse;

namespace MorseHuffman.Cli.Options;

internal sealed record EncodeOptions(
    string? Text,
    FileInfo? Input,
    FileInfo? Output,
    UnknownSymbolBehavior UnknownBehavior);
