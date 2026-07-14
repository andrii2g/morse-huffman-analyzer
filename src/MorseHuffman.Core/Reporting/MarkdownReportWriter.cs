using System.Globalization;
using System.Text;
using MorseHuffman.Core.Analysis;

namespace MorseHuffman.Core.Reporting;

public sealed class MarkdownReportWriter
{
    public string Write(AnalysisResult result, MarkdownReportOptions? options = null)
    {
        ArgumentNullException.ThrowIfNull(result);
        options ??= new MarkdownReportOptions();
        if (options.DecimalPlaces is < 2 or > 8)
        {
            throw new ArgumentException("Decimal places must be between 2 and 8.", nameof(options));
        }

        StringBuilder report = new();
        Line(report, "# Morse and Huffman Encoding Analysis");
        Line(report);
        WriteSource(report, result);
        if (result.Mode == AnalysisMode.Corpus)
        {
            WriteInputStatistics(report, result.TextStatistics!);
        }
        else
        {
            WriteProfile(report, result);
        }

        WriteSummary(report, result, options.DecimalPlaces);
        WriteInformationMetrics(report, result.Metrics, options.DecimalPlaces);
        if (result.MessageMetrics is not null)
        {
            WriteMessageMetrics(report, result.MessageMetrics, options.DecimalPlaces);
        }

        WriteSymbols(report, result.Symbols, options.DecimalPlaces);
        if (options.IncludeObservations)
        {
            WriteObservations(report, result.Observations);
        }

        WriteMethodology(report);
        return report.ToString();
    }

    private static void WriteSource(StringBuilder report, AnalysisResult result)
    {
        Line(report, "## Source");
        Line(report);
        Line(report, "| Field | Value |");
        Line(report, "|---|---|");
        Line(report, $"| Logical source | {Escape(result.SourceName)} |");
        Line(report, $"| Analysis mode | {result.Mode} |");
        Line(report);
    }

    private static void WriteInputStatistics(StringBuilder report, TextStatistics statistics)
    {
        Line(report, "## Input statistics");
        Line(report);
        Line(report, "| Metric | Value |");
        Line(report, "|---|---:|");
        Line(report, $"| Original characters | {Invariant(statistics.OriginalCharacterCount)} |");
        Line(report, $"| Analyzed A-Z letters | {Invariant(statistics.AnalyzedLetterCount)} |");
        Line(report, $"| Normalized words | {Invariant(statistics.WordCount)} |");
        Line(report, $"| Ignored non-whitespace characters | {Invariant(statistics.IgnoredCharacterCount)} |");
        Line(report);
    }

    private static void WriteProfile(StringBuilder report, AnalysisResult result)
    {
        var profile = result.Profile!;
        Line(report, "## Profile");
        Line(report);
        Line(report, "| Field | Value |");
        Line(report, "|---|---|");
        Line(report, $"| ID | {Escape(profile.Id)} |");
        Line(report, $"| Name | {Escape(profile.Name)} |");
        Line(report, $"| Description | {Escape(profile.Description ?? "N/A")} |");
        Line(report, $"| Data source | {Escape(profile.Source ?? "N/A")} |");
        Line(report, $"| Unit | {Escape(profile.Unit)} |");
        Line(report, $"| Total weight | {Invariant(profile.TotalWeight)} |");
        Line(report);
    }

    private static void WriteSummary(StringBuilder report, AnalysisResult result, int decimals)
    {
        EncodingMetrics metrics = result.Metrics;
        Line(report, "## Summary");
        Line(report);
        Line(report, "| Metric | Value |");
        Line(report, "|---|---:|");
        Line(report, $"| Analysis mode | {result.Mode} |");
        Line(report, $"| Distinct symbols | {result.Distribution.DistinctSymbolCount} |");
        Line(report, $"| Entropy | {Number(metrics.EntropyBitsPerSymbol, decimals)} bits/symbol |");
        Line(report, $"| Average Huffman length | {Number(metrics.AverageHuffmanBitsPerSymbol, decimals)} bits/symbol |");
        Line(report, $"| Fixed-width length | {metrics.FixedWidthBitsPerSymbol} bits/symbol |");
        Line(report, $"| Huffman efficiency | {Percent(metrics.HuffmanEfficiency, decimals)} |");
        Line(report, $"| Huffman redundancy | {Number(metrics.HuffmanRedundancyBitsPerSymbol, decimals)} bits/symbol |");
        Line(report, $"| Average Morse marks | {Number(metrics.AverageMorseMarksPerSymbol, decimals)} marks/symbol |");
        Line(report, $"| Average intrinsic Morse timing | {Number(metrics.AverageMorseTimingUnitsPerSymbol, decimals)} timing units/symbol |");
        Line(report);
    }

    private static void WriteInformationMetrics(StringBuilder report, EncodingMetrics metrics, int decimals)
    {
        Line(report, "## Information-theoretic metrics");
        Line(report);
        Line(report, "| Metric | Value |");
        Line(report, "|---|---:|");
        Line(report, $"| Entropy | {Number(metrics.EntropyBitsPerSymbol, decimals)} bits/symbol |");
        Line(report, $"| Average Huffman length | {Number(metrics.AverageHuffmanBitsPerSymbol, decimals)} bits/symbol |");
        Line(report, $"| Huffman redundancy | {Number(metrics.HuffmanRedundancyBitsPerSymbol, decimals)} bits/symbol |");
        Line(report, $"| Huffman savings vs fixed width | {Percent(metrics.HuffmanSavingsVsFixedWidth, decimals)} |");
        Line(report, $"| Morse mark overhead vs Huffman (abstract equal-symbol cost) | {Percent(metrics.MorseMarkOverheadVsHuffman, decimals)} |");
        Line(report);
    }

    private static void WriteMessageMetrics(StringBuilder report, MorseMessageMetrics metrics, int decimals)
    {
        double letters = metrics.LetterCount;
        Line(report, "## Message payload comparison");
        Line(report);
        Line(report, "| Metric | Total | Average per analyzed letter |");
        Line(report, "|---|---:|---:|");
        Line(report, $"| Fixed-width binary | {Invariant(metrics.FixedWidthPayloadBits)} bits | {Number(metrics.FixedWidthPayloadBits / letters, decimals)} bits |");
        Line(report, $"| Huffman payload | {Invariant(metrics.HuffmanPayloadBits)} bits | {Number(metrics.HuffmanPayloadBits / letters, decimals)} bits |");
        Line(report, $"| Morse marks | {Invariant(metrics.MorseMarkCount)} marks | {Number(metrics.MorseMarkCount / letters, decimals)} marks |");
        Line(report, $"| Morse full timing | {Invariant(metrics.MorseTimingUnits)} units | {Number(metrics.MorseTimingUnits / letters, decimals)} units |");
        Line(report);
        Line(report, "The units across these rows are not interchangeable.");
        Line(report);
    }

    private static void WriteSymbols(StringBuilder report, IReadOnlyList<SymbolAnalysis> symbols, int decimals)
    {
        Line(report, "## Per-symbol comparison");
        Line(report);
        Line(report, "| Symbol | Weight | Probability | Morse | Marks | Morse timing | Huffman | Bits |");
        Line(report, "|---|---:|---:|---|---:|---:|---|---:|");
        foreach (SymbolAnalysis row in symbols
                     .OrderByDescending(static row => row.Probability)
                     .ThenBy(static row => row.Symbol))
        {
            Line(report, $"| {row.Symbol} | {Invariant(row.Weight)} | {Percent(row.Probability, decimals)} | `{row.MorseCode}` | {row.MorseMarkCount} | {row.MorseIntrinsicTimingUnits} | `{row.HuffmanCode}` | {row.HuffmanBitLength} |");
        }

        Line(report);
    }

    private static void WriteObservations(StringBuilder report, IReadOnlyList<string> observations)
    {
        Line(report, "## Observations");
        Line(report);
        foreach (string observation in observations)
        {
            Line(report, $"- {observation}");
        }

        Line(report);
    }

    private static void WriteMethodology(StringBuilder report)
    {
        Line(report, "## Methodology and limitations");
        Line(report);
        Line(report, "Huffman coding minimizes expected binary prefix-code length for the selected distribution. The payload calculation assumes the decoder already knows the codebook, so codebook transmission overhead is excluded.");
        Line(report);
        Line(report, "Morse is not a binary prefix code. Dots and dashes have unequal duration, and communication requires intra-character, inter-character, and inter-word timing gaps. The equal-cost mark comparison is an abstract metric only. Morse was designed for human operators and operational usability.");
        Line(report);
        Line(report, "Profile results describe expected averages rather than an encoded message. Full message totals are therefore available only for corpus analysis.");
    }

    private static string Escape(string value) => value
        .Replace("\\", "\\\\", StringComparison.Ordinal)
        .Replace("|", "\\|", StringComparison.Ordinal)
        .Replace("\r\n", "<br>", StringComparison.Ordinal)
        .Replace("\r", "<br>", StringComparison.Ordinal)
        .Replace("\n", "<br>", StringComparison.Ordinal);

    private static string Number(double value, int decimals) =>
        value.ToString($"F{decimals}", CultureInfo.InvariantCulture);

    private static string Percent(double value, int decimals) =>
        $"{Number(value * 100, decimals)}%";

    private static string Invariant(long value) => value.ToString(CultureInfo.InvariantCulture);

    private static void Line(StringBuilder builder, string value = "") =>
        builder.Append(value).Append('\n');
}
