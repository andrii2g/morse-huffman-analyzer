# Morse Huffman Analyzer

CLI application for encoding and decoding International
Morse code and comparing Morse efficiency with a deterministic Huffman code for
the same English-letter distribution.

Morse and Huffman solve different problems. Huffman is a binary prefix code
that minimizes expected bit length for a known distribution. Morse uses dots,
dashes, and timing gaps designed for practical human communication. This tool
keeps bits, abstract Morse marks, and physical Morse timing units separate.

## Features

- International Morse encoding and decoding for A-Z, digits, and common punctuation
- configurable error, skip, and question-mark handling for unsupported input
- corpus-derived and bundled English letter-frequency analysis
- deterministic Huffman construction with explicit tie-breaking
- entropy, fixed-width, Huffman, Morse-mark, and Morse-timing metrics
- deterministic Markdown reports suitable for source control
- reusable core library with no console or file-system dependency
- trimming-compatible CLI and source-generated JSON parsing

## Prerequisites

- .NET SDK 10.0.100 or a later .NET 10 feature band

## Build and test

```bash
dotnet restore
dotnet build -c Release --no-restore
dotnet test -c Release --no-build
dotnet test -c Release --collect:"XPlat Code Coverage"
```

## Encode

```bash
dotnet run --project src/MorseHuffman.Cli -- encode "SOS"
# ... --- ...

dotnet run --project src/MorseHuffman.Cli -- encode "Hello world"
# .... . .-.. .-.. --- / .-- --- .-. .-.. -..

dotnet run --project src/MorseHuffman.Cli -- encode --input samples/sample.txt
```

Plain-text whitespace runs become one `/` word boundary. Use `--unknown error`,
`--unknown skip`, or `--unknown question-mark` to control unsupported symbols.

## Decode

```bash
dotnet run --project src/MorseHuffman.Cli -- decode "... --- ..."
# SOS

dotnet run --project src/MorseHuffman.Cli -- decode \
  ".... . .-.. .-.. --- / .-- --- .-. .-.. -.."
# HELLO WORLD
```

During decoding, whitespace separates tokens and only `/` represents a word
boundary.

## Analyze

Analyze a corpus and write a report:

```bash
dotnet run --project src/MorseHuffman.Cli -- \
  analyze --input samples/sample.txt --output artifacts/sample-report.md
```

Analyze the bundled English profile:

```bash
dotnet run --project src/MorseHuffman.Cli -- analyze --profile english
```

Custom profiles use the schema demonstrated in
[`samples/english-letter-frequencies.json`](samples/english-letter-frequencies.json).
The `unit` is either `percent` or `weight`; every `frequency` must be positive.

## Report excerpt

```text
Entropy                         4.1083 bits/symbol
Average Huffman length          4.1450 bits/symbol
Fixed-width length              5 bits/symbol
Average Morse marks             2.5250 marks/symbol
Average intrinsic Morse timing  6.1200 timing units/symbol
```

The complete checked-in example is
[`samples/expected-report.md`](samples/expected-report.md).

## Timing and information model

A dot lasts one timing unit and a dash lasts three. Gaps between marks,
characters, and words last one, three, and seven units respectively. Per-symbol
intrinsic timing excludes the inter-character gap; corpus totals include every
required gap and no trailing gap.

For symbol probabilities `p_i`, Shannon entropy is
`H = -sum(p_i * log2(p_i))`. Average Huffman length is the probability-weighted
mean of generated code lengths. For a nontrivial distribution, Huffman length
is at least the entropy and less than entropy plus one bit. Codebook
transmission cost is not included.

## Limitations

- analysis is restricted to English letters A-Z
- no audio, microphone decoding, playback, WPM, or Farnsworth timing
- no adaptive coding, compressed-file format, or binary file compressor
- Morse timing units and Huffman bits are not interchangeable
- profile analysis reports expected averages, not message totals

## Project structure

```text
src/MorseHuffman.Core       Domain logic, algorithms, metrics, and reports
src/MorseHuffman.Cli        Command parsing and UTF-8 input/output
tests/MorseHuffman.Core.Tests
tests/MorseHuffman.Cli.Tests
samples                     Example input, profile, Morse, and golden report
```

## Data source

The bundled English profile uses the letter-frequency table from Cornell's
40,000-word sample: <https://pi.math.cornell.edu/~mec/2003-2004/cryptography/subs/frequencies.html>.
Percentages are stored as integer hundredths and normalized by their actual
total of 9999.

## License

MIT. See [`LICENSE`](LICENSE).
