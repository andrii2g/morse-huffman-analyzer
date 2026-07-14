namespace MorseHuffman.Cli.Options;

internal sealed record AnalyzeOptions(
    string? Text,
    FileInfo? Input,
    FileInfo? Output,
    string? Profile,
    FileInfo? ProfileFile,
    int DecimalPlaces,
    bool NoObservations);
