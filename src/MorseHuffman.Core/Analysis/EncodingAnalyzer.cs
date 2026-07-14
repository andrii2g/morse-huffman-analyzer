using System.Collections.ObjectModel;
using System.Globalization;
using MorseHuffman.Core.Huffman;
using MorseHuffman.Core.Morse;

namespace MorseHuffman.Core.Analysis;

public sealed class EncodingAnalyzer
{
    private const double BoundsTolerance = 1e-12;

    public AnalysisResult Analyze(AnalysisRequest request)
    {
        ArgumentNullException.ThrowIfNull(request);
        HuffmanCodebook codebook = new HuffmanCodebookBuilder().Build(request.Distribution);
        List<SymbolAnalysis> rows = CreateRows(request.Distribution, codebook);
        EncodingMetrics metrics = CalculateMetrics(rows);
        ValidateBounds(metrics, request.Distribution.DistinctSymbolCount);
        MorseMessageMetrics? message = request.Mode == AnalysisMode.Corpus
            ? CalculateMessageMetrics(request, rows, metrics.FixedWidthBitsPerSymbol)
            : null;
        TextStatistics? statistics = request.Text is null
            ? null
            : new TextStatistics(
                request.Text.OriginalCharacterCount,
                request.Text.AnalyzedLetterCount,
                request.Text.WordCount,
                request.Text.IgnoredCharacterCount);
        IReadOnlyList<string> observations = CreateObservations(request, rows, metrics);

        return new AnalysisResult(
            request.Mode,
            request.SourceName,
            request.Profile,
            statistics,
            request.Distribution,
            codebook,
            new ReadOnlyCollection<SymbolAnalysis>(rows),
            metrics,
            message,
            observations);
    }

    private static List<SymbolAnalysis> CreateRows(
        FrequencyDistribution distribution,
        HuffmanCodebook codebook)
    {
        List<SymbolAnalysis> rows = [];
        foreach ((char symbol, long weight) in distribution.Counts.OrderBy(static pair => pair.Key))
        {
            _ = MorseAlphabet.TryEncode(symbol, out string morse);
            string huffman = codebook.GetCode(symbol);
            rows.Add(new SymbolAnalysis(
                symbol,
                weight,
                distribution.GetProbability(symbol),
                morse,
                MorseTiming.GetMarkCount(morse),
                MorseTiming.GetIntrinsicTimingUnits(morse),
                huffman,
                huffman.Length));
        }

        return rows;
    }

    private static EncodingMetrics CalculateMetrics(IReadOnlyList<SymbolAnalysis> rows)
    {
        double entropy = rows.Sum(static row => -row.Probability * Math.Log2(row.Probability));
        double huffman = rows.Sum(static row => row.Probability * row.HuffmanBitLength);
        double marks = rows.Sum(static row => row.Probability * row.MorseMarkCount);
        double timing = rows.Sum(static row => row.Probability * row.MorseIntrinsicTimingUnits);
        int fixedWidth = rows.Count == 1 ? 1 : (int)Math.Ceiling(Math.Log2(rows.Count));

        return new EncodingMetrics(
            entropy,
            huffman,
            marks,
            timing,
            fixedWidth,
            entropy / huffman,
            huffman - entropy,
            1 - (huffman / fixedWidth),
            (marks / huffman) - 1);
    }

    private static MorseMessageMetrics CalculateMessageMetrics(
        AnalysisRequest request,
        IReadOnlyList<SymbolAnalysis> rows,
        int fixedWidth)
    {
        Dictionary<char, SymbolAnalysis> bySymbol = rows.ToDictionary(static row => row.Symbol);
        long marks = 0;
        long huffmanBits = 0;
        foreach ((char symbol, long count) in request.Distribution.Counts)
        {
            SymbolAnalysis row = bySymbol[symbol];
            marks = checked(marks + checked(count * row.MorseMarkCount));
            huffmanBits = checked(huffmanBits + checked(count * row.HuffmanBitLength));
        }

        long letters = request.Text!.AnalyzedLetterCount;
        return new MorseMessageMetrics(
            letters,
            request.Text.WordCount,
            marks,
            MorseTiming.GetMessageTimingUnits(request.Text.Words),
            huffmanBits,
            checked(letters * fixedWidth));
    }

    private static void ValidateBounds(EncodingMetrics metrics, int symbolCount)
    {
        if (symbolCount == 1)
        {
            return;
        }

        if (metrics.EntropyBitsPerSymbol > metrics.AverageHuffmanBitsPerSymbol + BoundsTolerance ||
            metrics.AverageHuffmanBitsPerSymbol >= metrics.EntropyBitsPerSymbol + 1 + BoundsTolerance)
        {
            throw new InvalidOperationException("Huffman average length is outside its theoretical bounds.");
        }
    }

    private static IReadOnlyList<string> CreateObservations(
        AnalysisRequest request,
        IReadOnlyList<SymbolAnalysis> rows,
        EncodingMetrics metrics)
    {
        SymbolAnalysis mostFrequent = rows
            .OrderByDescending(static row => row.Probability)
            .ThenBy(static row => row.Symbol)
            .First();
        List<string> observations =
        [
            $"Most frequent symbol: {mostFrequent.Symbol} (Morse {mostFrequent.MorseMarkCount} marks, Huffman {mostFrequent.HuffmanBitLength} bits).",
            mostFrequent.MorseMarkCount == 1
                ? "The most frequent symbol has a one-mark Morse code."
                : "The most frequent symbol does not have a one-mark Morse code.",
            $"Huffman average length is {metrics.AverageHuffmanBitsPerSymbol.ToString("F4", CultureInfo.InvariantCulture)} bits/symbol versus {metrics.EntropyBitsPerSymbol.ToString("F4", CultureInfo.InvariantCulture)} bits/symbol of entropy.",
            $"Huffman savings versus fixed width are {(metrics.HuffmanSavingsVsFixedWidth * 100).ToString("F2", CultureInfo.InvariantCulture)}%.",
            "Morse marks are not equivalent to binary bits.",
            "Dots and dashes have different physical duration."
        ];

        if (request.Text is { IgnoredCharacterCount: > 0 } text)
        {
            observations.Add($"Ignored non-letter characters: {text.IgnoredCharacterCount.ToString(CultureInfo.InvariantCulture)}.");
        }

        return new ReadOnlyCollection<string>(observations);
    }
}
