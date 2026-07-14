namespace MorseHuffman.Core.Reporting;

public sealed record MarkdownReportOptions(
    bool IncludeObservations = true,
    int DecimalPlaces = 4);
