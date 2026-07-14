# PLAN.md — Morse Huffman Analyzer

## 1. Implementation mandate

Implement a complete, production-quality educational repository named:

```text
morse-huffman-analyzer
```

The repository must contain a .NET 10 command-line application and a reusable core library that:

1. Encodes plain text as International Morse code.
2. Decodes International Morse code back to text.
3. Analyzes the frequency distribution of English letters in either:
   - a supplied text corpus; or
   - a bundled English-language frequency profile.
4. Builds a deterministic Huffman codebook for that distribution.
5. Compares Morse and Huffman efficiency using:
   - code-symbol length;
   - real Morse timing units;
   - entropy;
   - average Huffman code length;
   - fixed-width encoding;
   - relative overhead and efficiency.
6. Produces a deterministic Markdown analysis report.
7. Runs on Windows, Linux, and macOS.
8. Remains compatible with full trimming.

Codex must implement the whole repository, run the build and test suite, and leave no placeholder code, unfinished TODO items, mocked implementations, or pseudo-code.

All text files must be stored as UTF-8 without a byte-order mark and must use LF line endings.

---

## 2. Product identity

### Repository name

```text
morse-huffman-analyzer
```

### Executable name

```text
morse
```

### GitHub description

```text
.NET 10 CLI for encoding and decoding Morse code and comparing Morse efficiency with deterministic Huffman coding.
```

### GitHub topics

```text
dotnet
dotnet-10
csharp
morse-code
huffman-coding
information-theory
compression
algorithms
cli
entropy
education
```

### License

Use the MIT license.

---

## 3. Goals

The repository must be small enough to understand in one sitting while still demonstrating useful engineering and algorithmic concepts.

Primary goals:

- provide a useful Morse encoder and decoder;
- implement Huffman tree construction without a Huffman package;
- show why Morse resembles a frequency-aware code;
- show why Morse is not directly equivalent to a binary prefix code;
- use explicit and reproducible metrics;
- provide clean library APIs independent of the CLI;
- make all results deterministic;
- include comprehensive automated tests;
- produce a readable report suitable for committing to GitHub.

---

## 4. Non-goals

Do not implement any of the following in the initial version:

- audio generation;
- audio or microphone decoding;
- Farnsworth timing;
- WPM playback;
- adaptive Huffman coding;
- arithmetic coding;
- binary file compression;
- a custom compressed-file format;
- a graphical user interface;
- a web application;
- localization;
- non-Latin Morse alphabets;
- dependency injection;
- `Microsoft.Extensions.Hosting`;
- logging frameworks;
- configuration frameworks;
- database storage;
- telemetry;
- network access;
- benchmarks;
- Native AOT publishing;
- plug-in loading;
- reflection-based command discovery.

The project is an educational CLI, not a general compression product.

---

## 5. Required technology

Use:

- .NET SDK 10;
- target framework `net10.0`;
- C# 14;
- `System.CommandLine` version `2.0.10`;
- `xunit.v3` version `3.2.2`;
- `xunit.runner.visualstudio` version `3.1.5`;
- `Microsoft.NET.Test.Sdk` version `18.7.0`;
- `coverlet.collector` version `10.0.1`;
- `System.Text.Json` from the framework;
- `PriorityQueue<TElement, TPriority>` from `System.Collections.Generic`.

Do not add any other runtime dependency.

Use central package management through `Directory.Packages.props`.

---

## 6. High-level architecture

Create two production projects and two test projects:

```text
MorseHuffman.Core
    Pure domain logic, algorithms, normalization, calculations, and report generation.
    No Console access.
    No System.CommandLine dependency.
    No direct process termination.
    No environment-dependent behavior.

MorseHuffman.Cli
    Command definitions, argument parsing, input/output routing, diagnostics, and exit codes.
    References MorseHuffman.Core.

MorseHuffman.Core.Tests
    Unit tests for all core behavior.

MorseHuffman.Cli.Tests
    Tests for command parsing and end-to-end in-process command execution.
```

The CLI must be thin. Algorithms and calculations belong in the core library.

---

## 7. Repository structure

Create exactly this baseline structure:

```text
morse-huffman-analyzer/
├── .editorconfig
├── .gitattributes
├── .gitignore
├── Directory.Build.props
├── Directory.Packages.props
├── global.json
├── LICENSE
├── MorseHuffmanAnalyzer.slnx
├── PLAN.md
├── README.md
├── samples/
│   ├── english-letter-frequencies.json
│   ├── sample.txt
│   ├── sample.morse.txt
│   └── expected-report.md
├── src/
│   ├── MorseHuffman.Core/
│   │   ├── MorseHuffman.Core.csproj
│   │   ├── Analysis/
│   │   │   ├── AnalysisMode.cs
│   │   │   ├── AnalysisRequest.cs
│   │   │   ├── AnalysisResult.cs
│   │   │   ├── EncodingAnalyzer.cs
│   │   │   ├── EncodingMetrics.cs
│   │   │   ├── FrequencyDistribution.cs
│   │   │   ├── FrequencyDistributionFactory.cs
│   │   │   ├── MorseMessageMetrics.cs
│   │   │   ├── SymbolAnalysis.cs
│   │   │   └── TextStatistics.cs
│   │   ├── Huffman/
│   │   │   ├── HuffmanCodebook.cs
│   │   │   ├── HuffmanCodebookBuilder.cs
│   │   │   ├── HuffmanNode.cs
│   │   │   ├── HuffmanPriority.cs
│   │   │   └── HuffmanTreeValidator.cs
│   │   ├── Morse/
│   │   │   ├── MorseAlphabet.cs
│   │   │   ├── MorseCodec.cs
│   │   │   ├── MorseDecodeError.cs
│   │   │   ├── MorseDecodeResult.cs
│   │   │   ├── MorseEncodeError.cs
│   │   │   ├── MorseEncodeResult.cs
│   │   │   ├── MorseFormatting.cs
│   │   │   ├── MorseTiming.cs
│   │   │   └── UnknownSymbolBehavior.cs
│   │   ├── Profiles/
│   │   │   ├── BuiltInFrequencyProfiles.cs
│   │   │   ├── FrequencyProfile.cs
│   │   │   ├── FrequencyProfileLoader.cs
│   │   │   └── FrequencyProfileSymbol.cs
│   │   ├── Reporting/
│   │   │   ├── MarkdownReportOptions.cs
│   │   │   └── MarkdownReportWriter.cs
│   │   └── Text/
│   │       ├── AnalysisTextNormalizer.cs
│   │       └── TextInputSummary.cs
│   └── MorseHuffman.Cli/
│       ├── MorseHuffman.Cli.csproj
│       ├── CliApplication.cs
│       ├── ExitCodes.cs
│       ├── Program.cs
│       ├── Commands/
│       │   ├── AnalyzeCommandFactory.cs
│       │   ├── DecodeCommandFactory.cs
│       │   └── EncodeCommandFactory.cs
│       ├── Infrastructure/
│       │   ├── CliConsole.cs
│       │   ├── IAppConsole.cs
│       │   ├── InputResolver.cs
│       │   ├── OutputWriter.cs
│       │   └── PhysicalAppConsole.cs
│       └── Options/
│           ├── AnalyzeOptions.cs
│           ├── DecodeOptions.cs
│           └── EncodeOptions.cs
└── tests/
    ├── MorseHuffman.Core.Tests/
    │   ├── MorseHuffman.Core.Tests.csproj
    │   ├── Analysis/
    │   │   ├── EncodingAnalyzerTests.cs
    │   │   ├── FrequencyDistributionFactoryTests.cs
    │   │   └── MorseMessageMetricsTests.cs
    │   ├── Huffman/
    │   │   ├── HuffmanCodebookBuilderTests.cs
    │   │   └── HuffmanTreeValidatorTests.cs
    │   ├── Morse/
    │   │   ├── MorseAlphabetTests.cs
    │   │   ├── MorseCodecDecodeTests.cs
    │   │   ├── MorseCodecEncodeTests.cs
    │   │   └── MorseTimingTests.cs
    │   ├── Profiles/
    │   │   └── FrequencyProfileLoaderTests.cs
    │   └── Reporting/
    │       └── MarkdownReportWriterTests.cs
    └── MorseHuffman.Cli.Tests/
        ├── MorseHuffman.Cli.Tests.csproj
        ├── AnalyzeCommandTests.cs
        ├── DecodeCommandTests.cs
        ├── EncodeCommandTests.cs
        └── TestAppConsole.cs
```

Minor consolidation is permitted only when it makes the implementation clearer. Do not collapse all code into a few large files.

---

## 8. Repository-level configuration

### 8.1 `global.json`

Use:

```json
{
  "sdk": {
    "version": "10.0.100",
    "rollForward": "latestFeature",
    "allowPrerelease": false
  }
}
```

### 8.2 `Directory.Build.props`

Use these shared properties:

```xml
<Project>
  <PropertyGroup>
    <TargetFramework>net10.0</TargetFramework>
    <LangVersion>14.0</LangVersion>
    <Nullable>enable</Nullable>
    <ImplicitUsings>enable</ImplicitUsings>
    <TreatWarningsAsErrors>true</TreatWarningsAsErrors>
    <AnalysisLevel>latest</AnalysisLevel>
    <EnforceCodeStyleInBuild>true</EnforceCodeStyleInBuild>
    <Deterministic>true</Deterministic>
    <ContinuousIntegrationBuild Condition="'$(CI)' == 'true'">true</ContinuousIntegrationBuild>
  </PropertyGroup>
</Project>
```

Do not suppress compiler or trimming warnings globally.

### 8.3 `Directory.Packages.props`

Use:

```xml
<Project>
  <PropertyGroup>
    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>
  </PropertyGroup>

  <ItemGroup>
    <PackageVersion Include="System.CommandLine" Version="2.0.10" />
    <PackageVersion Include="Microsoft.NET.Test.Sdk" Version="18.7.0" />
    <PackageVersion Include="xunit.v3" Version="3.2.2" />
    <PackageVersion Include="xunit.runner.visualstudio" Version="3.1.5" />
    <PackageVersion Include="coverlet.collector" Version="10.0.1" />
  </ItemGroup>
</Project>
```

### 8.4 Core project properties

Do not add package references to the core project.

### 8.5 CLI project properties

`MorseHuffman.Cli.csproj` must include:

```xml
<PropertyGroup>
  <OutputType>Exe</OutputType>
  <AssemblyName>morse</AssemblyName>
  <RootNamespace>MorseHuffman.Cli</RootNamespace>
  <PublishTrimmed>true</PublishTrimmed>
  <TrimMode>full</TrimMode>
  <InvariantGlobalization>true</InvariantGlobalization>
</PropertyGroup>
```

Add:

```xml
<ItemGroup>
  <PackageReference Include="System.CommandLine" />
  <ProjectReference Include="../MorseHuffman.Core/MorseHuffman.Core.csproj" />
</ItemGroup>
```

### 8.6 Test projects

Each test project must be an xUnit v3 executable:

```xml
<PropertyGroup>
  <OutputType>Exe</OutputType>
</PropertyGroup>
```

Each test project must reference:

```xml
<PackageReference Include="Microsoft.NET.Test.Sdk" />
<PackageReference Include="xunit.v3" />
<PackageReference Include="xunit.runner.visualstudio">
  <PrivateAssets>all</PrivateAssets>
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
</PackageReference>
<PackageReference Include="coverlet.collector">
  <PrivateAssets>all</PrivateAssets>
  <IncludeAssets>runtime; build; native; contentfiles; analyzers; buildtransitive</IncludeAssets>
</PackageReference>
```

Use the VSTest runner for `dotnet test`; do not opt the solution into Microsoft
Testing Platform in `global.json`. This preserves the documented
`--collect:"XPlat Code Coverage"` workflow.

---

## 9. Coding rules

Codex must follow these rules:

- use file-scoped namespaces;
- use immutable records or sealed classes for result models;
- prefer `IReadOnlyDictionary<TKey, TValue>` for published codebooks;
- validate all public method arguments;
- throw `ArgumentNullException` for null required arguments;
- throw `ArgumentException` for invalid domain values;
- use `StringComparer.Ordinal` or `StringComparer.OrdinalIgnoreCase` explicitly;
- use invariant formatting for generated reports;
- do not use current culture for numeric output;
- do not use reflection;
- do not use dynamic code generation;
- do not use regular expressions where a simple parser is clearer;
- do not read files from core algorithms;
- do not call `Console` outside the CLI infrastructure layer;
- do not call `Environment.Exit`;
- return exit codes from `Main`;
- use asynchronous APIs for file and redirected-stream I/O;
- pass a `CancellationToken` through asynchronous application methods;
- avoid unnecessary abstraction layers;
- avoid generic repositories, services, factories, or result wrappers unrelated to the domain;
- include XML documentation only for public core APIs where it adds meaningful information;
- keep methods focused and generally below approximately 40 lines;
- keep generated output deterministic;
- use checked arithmetic where accumulated counts could overflow;
- use `long` for counts and total costs;
- use `double` for probabilities, entropy, and averages;
- compare floating-point test results with an explicit precision or tolerance.

---

## 10. International Morse alphabet

Implement the International Morse mappings as immutable, process-wide data.

### 10.1 Letters

```text
A .-
B -...
C -.-.
D -..
E .
F ..-.
G --.
H ....
I ..
J .---
K -.-
L .-..
M --
N -.
O ---
P .--.
Q --.-
R .-.
S ...
T -
U ..-
V ...-
W .--
X -..-
Y -.--
Z --..
```

### 10.2 Digits

```text
0 -----
1 .----
2 ..---
3 ...--
4 ....-
5 .....
6 -....
7 --...
8 ---..
9 ----.
```

### 10.3 Punctuation

Support these punctuation symbols:

```text
.  .-.-.-
,  --..--
?  ..--..
'  .----.
!  -.-.--
/  -..-.
(  -.--.
)  -.--.-
&  .-...
:  ---...
;  -.-.-.
=  -...-
+  .-.-.
-  -....-
_  ..--.-
"  .-..-.
$  ...-..-
@  .--.-.
```

### 10.4 Spaces

A plain-text whitespace run represents one word boundary.

Canonical encoded output must use:

- one ASCII space between Morse character tokens;
- the token `/` as the word separator;
- one ASCII space on each side of `/`.

Example:

```text
HELLO WORLD
```

becomes:

```text
.... . .-.. .-.. --- / .-- --- .-. .-.. -..
```

### 10.5 Alphabet implementation requirements

`MorseAlphabet` must expose:

```csharp
public static IReadOnlyDictionary<char, string> EncodeMap { get; }
public static IReadOnlyDictionary<string, char> DecodeMap { get; }

public static bool TryEncode(char symbol, out string code);
public static bool TryDecode(string code, out char symbol);
```

Requirements:

- keys in `EncodeMap` are uppercase;
- `DecodeMap` is created from the encoding map;
- startup validation must detect duplicate Morse codes;
- maps must not be mutable through the public API;
- `/` is a separator and is not part of `DecodeMap`;
- spaces are handled by the codec, not the alphabet.

---

## 11. Morse codec behavior

### 11.1 Public API

Implement:

```csharp
public sealed class MorseCodec
{
    public MorseEncodeResult Encode(
        string text,
        UnknownSymbolBehavior unknownSymbolBehavior = UnknownSymbolBehavior.Error);

    public MorseDecodeResult Decode(
        string morse,
        UnknownSymbolBehavior unknownSymbolBehavior = UnknownSymbolBehavior.Error);
}
```

Both methods must throw `ArgumentNullException` for a null input. Empty and
whitespace-only inputs are valid at the core API layer and return successful
results with an empty output, no errors, and zero skipped or replaced counts.
The CLI applies its own source validation rules described in section 22.2.

Define:

```csharp
public enum UnknownSymbolBehavior
{
    Error = 0,
    Skip = 1,
    QuestionMark = 2
}
```

### 11.2 Encoding normalization

Encoding must:

1. enumerate input characters;
2. convert letters with `char.ToUpperInvariant`;
3. collapse any non-empty run of `char.IsWhiteSpace` characters to one word boundary;
4. trim leading and trailing word boundaries;
5. emit canonical separators;
6. preserve supported punctuation and digits;
7. apply the selected unknown-symbol behavior.

No Unicode transliteration is required.

### 11.3 Encoding unknown symbols

For a character not found in `MorseAlphabet.EncodeMap`:

- `Error`
  - add a `MorseEncodeError`;
  - do not produce partial success at the CLI layer;
  - the core result may contain the successfully encoded parts for diagnostic purposes;
- `Skip`
  - omit the unsupported character;
  - record it as skipped in the result;
- `QuestionMark`
  - encode it as the supported question mark code `..--..`;
  - record that a replacement occurred.

Define an error record containing at least:

```csharp
public sealed record MorseEncodeError(
    int CharacterIndex,
    char Character,
    string Message);
```

Define a result containing at least:

```csharp
public sealed record MorseEncodeResult(
    string Morse,
    IReadOnlyList<MorseEncodeError> Errors,
    int SkippedSymbolCount,
    int ReplacedSymbolCount)
{
    public bool Success => Errors.Count == 0;
}
```

### 11.4 Decoding grammar

The decoder must accept:

- dots and dashes within a Morse token;
- any whitespace between Morse tokens;
- `/` as a word-boundary token;
- line breaks between tokens.

Canonical decoding examples:

```text
... --- ...
```

returns:

```text
SOS
```

```text
.... .. / - .... . .-. .
```

returns:

```text
HI THERE
```

The decoder must treat a slash as a word boundary even when adjacent whitespace is irregular:

```text
.... ..   /    - .... . .-. .
```

Consecutive word separators are malformed input. A leading or trailing `/` is also malformed input.

Do not interpret three spaces as a word boundary. Only `/` represents a word boundary during decoding. Whitespace only separates tokens.

### 11.5 Decoding unknown tokens

A token is invalid when:

- it contains a character other than `.` or `-`;
- it is a dot/dash sequence not present in the alphabet;
- it is an empty logical token caused by malformed separators.

For invalid tokens:

- `Error`
  - add a `MorseDecodeError`;
- `Skip`
  - omit the token and record it as skipped;
- `QuestionMark`
  - append `?` and record a replacement.

Malformed word separators use boundary recovery rather than character-token
replacement:

- `Error` records one error for each offending slash;
- `Skip` omits each offending slash and increments `SkippedTokenCount`;
- `QuestionMark` omits each offending slash without emitting `?` and increments
  `ReplacedTokenCount`;
- in a run of separators between decoded symbols, preserve the first slash as
  the valid word boundary and treat every additional slash as offending;
- recovered output must never have leading, trailing, or duplicate spaces.

The core decoder continues processing after malformed separators so its
diagnostic result contains the normalized successfully decoded text. The CLI
suppresses that text when `Error` produces any errors.

Required recovery examples:

| Input | Behavior | Text | Errors | Skipped | Replaced | Offending token index |
|---|---|---|---:|---:|---:|---:|
| `/ .-` | `Error` | `A` | 1 | 0 | 0 | 0 |
| `/ .-` | `Skip` | `A` | 0 | 1 | 0 | N/A |
| `/ .-` | `QuestionMark` | `A` | 0 | 0 | 1 | N/A |
| `.- /` | `Error` | `A` | 1 | 0 | 0 | 1 |
| `.- /` | `Skip` | `A` | 0 | 1 | 0 | N/A |
| `.- /` | `QuestionMark` | `A` | 0 | 0 | 1 | N/A |
| `.- // -...` | `Error` | `A B` | 1 | 0 | 0 | 2 |
| `.- // -...` | `Skip` | `A B` | 0 | 1 | 0 | N/A |
| `.- // -...` | `QuestionMark` | `A B` | 0 | 0 | 1 | N/A |

Define:

```csharp
public sealed record MorseDecodeError(
    int TokenIndex,
    string Token,
    string Message);
```

Define:

```csharp
public sealed record MorseDecodeResult(
    string Text,
    IReadOnlyList<MorseDecodeError> Errors,
    int SkippedTokenCount,
    int ReplacedTokenCount)
{
    public bool Success => Errors.Count == 0;
}
```

### 11.6 Position semantics

- `CharacterIndex` is zero-based in the original .NET string.
- `TokenIndex` is zero-based among logical Morse tokens, including `/`.
- Error messages must be clear and deterministic.
- Tests must not rely on OS-specific line endings.

---

## 12. Morse timing model

Implement the standard relative timing model:

```text
dot duration                       1 unit
dash duration                      3 units
gap between marks in one character 1 unit
gap between encoded characters     3 units
gap between words                  7 units
```

Define constants in `MorseTiming`:

```csharp
public const int DotUnits = 1;
public const int DashUnits = 3;
public const int IntraCharacterGapUnits = 1;
public const int CharacterGapUnits = 3;
public const int WordGapUnits = 7;
```

Implement:

```csharp
public static int GetMarkCount(string morseCode);
public static int GetIntrinsicTimingUnits(string morseCode);
```

`GetIntrinsicTimingUnits` includes:

- all dot and dash durations;
- all one-unit gaps between marks within the same character;
- no character gap;
- no word gap.

Examples:

```text
E "."    => mark count 1, intrinsic timing 1
T "-"    => mark count 1, intrinsic timing 3
A ".-"   => mark count 2, intrinsic timing 5
S "..."  => mark count 3, intrinsic timing 5
O "---"  => mark count 3, intrinsic timing 11
```

For a complete normalized message, calculate the full timing as:

```text
sum of intrinsic character timings
+ 3 units between adjacent characters in the same word
+ 7 units between adjacent words
```

Do not add a trailing character or word gap.

---

## 13. Analysis text normalization

Efficiency analysis is intentionally restricted to English letters `A-Z`.

`AnalysisTextNormalizer` must:

1. convert letters to uppercase invariant;
2. retain only `A-Z` as analyzable symbols;
3. treat any run of whitespace as a word boundary;
4. treat unsupported characters and punctuation as separators only when they separate letter runs;
5. avoid creating duplicate word boundaries;
6. trim leading and trailing word boundaries;
7. count ignored non-whitespace characters;
8. return both:
   - a contiguous letter stream for frequency and Huffman analysis;
   - a normalized list of words for full Morse message timing.

Examples:

```text
"Hello, world!"
```

normalizes to words:

```text
HELLO
WORLD
```

and letter stream:

```text
HELLOWORLD
```

```text
"A1B"
```

normalizes to:

```text
A
B
```

because the unsupported digit separates the letter runs for analysis.

The encoder itself still supports digits and punctuation. This restriction applies only to the Morse-versus-Huffman comparison.

If normalization yields no `A-Z` letters, analysis must fail with a domain validation error.

Define:

```csharp
public sealed record TextInputSummary(
    string LetterStream,
    IReadOnlyList<string> Words,
    long OriginalCharacterCount,
    long AnalyzedLetterCount,
    long WordCount,
    long IgnoredCharacterCount);
```

---

## 14. Frequency distributions

### 14.1 Model

Define an immutable `FrequencyDistribution` with:

```csharp
public sealed class FrequencyDistribution
{
    public IReadOnlyDictionary<char, long> Counts { get; }
    public long TotalCount { get; }
    public int DistinctSymbolCount { get; }

    public double GetProbability(char symbol);
}
```

Requirements:

- symbols must be uppercase `A-Z`;
- counts must be positive;
- zero-count symbols must not be stored;
- total count must be calculated with checked `long` arithmetic;
- exposed data must not be mutable;
- enumeration for reports must be deterministic.

### 14.2 Corpus distribution

Build a corpus distribution from `TextInputSummary.LetterStream`.

The count of each symbol is the exact occurrence count in the supplied normalized text.

### 14.3 Profile distribution

A profile uses weights rather than corpus occurrence counts. Convert decimal percentage values to deterministic integer weights.

For the bundled profile, store frequencies with two decimal places and convert them to integer hundredths of a percent:

```text
12.02 => 1202
9.10  => 910
0.07  => 7
```

The profile total is therefore `9999`, because the source percentages sum to `99.99` due to rounding. Always normalize probabilities by the actual total weight instead of assuming exactly `10000`.

---

## 15. Bundled English frequency profile

Create `samples/english-letter-frequencies.json` with this exact logical data:

```json
{
  "id": "english-cornell-40000-words",
  "name": "English letter frequency — Cornell 40,000-word sample",
  "description": "Relative frequencies for A-Z based on a sample of 40,000 English words.",
  "source": "https://pi.math.cornell.edu/~mec/2003-2004/cryptography/subs/frequencies.html",
  "unit": "percent",
  "symbols": [
    { "symbol": "A", "frequency": 8.12 },
    { "symbol": "B", "frequency": 1.49 },
    { "symbol": "C", "frequency": 2.71 },
    { "symbol": "D", "frequency": 4.32 },
    { "symbol": "E", "frequency": 12.02 },
    { "symbol": "F", "frequency": 2.30 },
    { "symbol": "G", "frequency": 2.03 },
    { "symbol": "H", "frequency": 5.92 },
    { "symbol": "I", "frequency": 7.31 },
    { "symbol": "J", "frequency": 0.10 },
    { "symbol": "K", "frequency": 0.69 },
    { "symbol": "L", "frequency": 3.98 },
    { "symbol": "M", "frequency": 2.61 },
    { "symbol": "N", "frequency": 6.95 },
    { "symbol": "O", "frequency": 7.68 },
    { "symbol": "P", "frequency": 1.82 },
    { "symbol": "Q", "frequency": 0.11 },
    { "symbol": "R", "frequency": 6.02 },
    { "symbol": "S", "frequency": 6.28 },
    { "symbol": "T", "frequency": 9.10 },
    { "symbol": "U", "frequency": 2.88 },
    { "symbol": "V", "frequency": 1.11 },
    { "symbol": "W", "frequency": 2.09 },
    { "symbol": "X", "frequency": 0.17 },
    { "symbol": "Y", "frequency": 2.11 },
    { "symbol": "Z", "frequency": 0.07 }
  ]
}
```

`BuiltInFrequencyProfiles` must expose the same profile without reading a file at runtime. The JSON file is a sample and documented data source, not a runtime requirement.

Do not embed arbitrary files as resources. Represent the built-in profile as source-defined immutable data so publishing does not depend on locating a data file.

`FrequencyProfileLoader` exists to allow a user-provided JSON profile through the CLI.

---

## 16. Frequency profile JSON validation

A custom profile must satisfy:

- `id` is non-empty;
- `name` is non-empty;
- `unit` is `percent` or `weight`;
- `symbols` contains at least two entries;
- every symbol is a one-character string from `A` through `Z`;
- symbols are unique case-insensitively;
- every frequency is finite and greater than zero;
- no unsupported properties need special handling;
- the total frequency is greater than zero.

Deserialize custom JSON into internal document DTOs. The symbol DTO must retain
`frequency` as a `JsonElement` so validation can interpret the number according
to the profile unit without first losing integer precision:

```csharp
internal sealed record FrequencyProfileDocument(
    string? Id,
    string? Name,
    string? Description,
    string? Source,
    string? Unit,
    IReadOnlyList<FrequencyProfileSymbolDocument>? Symbols);

internal sealed record FrequencyProfileSymbolDocument(
    string? Symbol,
    JsonElement Frequency);
```

The JSON property name remains `frequency` for both supported units. After all
validation succeeds, convert the document DTO to public immutable profile
models whose symbols contain exact positive `long` weights. Calculate the total
weight with checked `long` arithmetic.

For `percent`, require `frequency` to be a JSON number accepted by
`JsonElement.TryGetDouble`. It must be finite and greater than zero. Verify that
`frequency * 100` is finite and can be rounded into the positive `long` range,
then convert it to an integer weight by:

```text
round(frequency * 100, MidpointRounding.AwayFromZero)
```

Reject a value that rounds to zero or whose scaled or rounded value is outside
the `long` range.

For `weight`, require `frequency` to be a positive JSON integer accepted by
`JsonElement.TryGetInt64`. Do not pass it through `double`.

Use source-generated `System.Text.Json` serialization metadata so full trimming
does not require reflection-based serialization metadata.

Create a JSON serializer context in the core project with camel-case JSON names
and case-sensitive property matching:

```csharp
[JsonSourceGenerationOptions(
    PropertyNamingPolicy = JsonKnownNamingPolicy.CamelCase,
    PropertyNameCaseInsensitive = false)]
[JsonSerializable(typeof(FrequencyProfileDocument))]
internal partial class FrequencyProfileJsonContext : JsonSerializerContext;
```

Add the corresponding file to the structure when implementing.

---

## 17. Deterministic Huffman implementation

### 17.1 Scope

Huffman coding is used to construct and analyze a codebook. The CLI does not expose a binary compressor or decompressor.

The implementation must:

- accept a `FrequencyDistribution`;
- construct a binary Huffman tree;
- assign `0` to a left edge and `1` to a right edge;
- generate one code per symbol;
- be deterministic even when frequencies are equal;
- validate that the result is prefix-free;
- support a single-symbol distribution defensively, even though a valid profile requires at least two symbols.

### 17.2 Node model

Implement a sealed node model with:

```csharp
internal sealed class HuffmanNode
{
    public char? Symbol { get; }
    public long Weight { get; }
    public char MinimumSymbol { get; }
    public long Sequence { get; }
    public HuffmanNode? Left { get; }
    public HuffmanNode? Right { get; }
    public bool IsLeaf => Symbol.HasValue;
}
```

Invariants:

- leaves have a symbol and no children;
- internal nodes have both children and no symbol;
- `Weight` is positive;
- internal weight equals checked sum of children;
- `MinimumSymbol` is the lowest symbol anywhere in the subtree;
- `Sequence` is monotonically assigned by the builder.

### 17.3 Priority ordering

`PriorityQueue<TElement, TPriority>` does not guarantee FIFO behavior for equal priorities. Therefore, use a priority type implementing total deterministic ordering.

Implement `HuffmanPriority` with comparison order:

1. smaller `Weight`;
2. leaf before internal node;
3. smaller `MinimumSymbol`;
4. smaller `Sequence`.

Conceptual model:

```csharp
internal readonly record struct HuffmanPriority(
    long Weight,
    int NodeKind,
    char MinimumSymbol,
    long Sequence) : IComparable<HuffmanPriority>;
```

Use:

```text
NodeKind = 0 for a leaf
NodeKind = 1 for an internal node
```

Every enqueued node must have a unique sequence value, making the priority ordering total.

### 17.4 Tree construction

Algorithm:

1. enumerate the distribution by symbol ascending;
2. create one leaf per symbol;
3. enqueue each leaf;
4. while the queue contains more than one node:
   - dequeue the two minimum-priority nodes;
   - the first dequeued node becomes `Left`;
   - the second becomes `Right`;
   - create an internal parent with checked combined weight;
   - enqueue the parent;
5. the final node is the root;
6. recursively or iteratively traverse:
   - left appends `0`;
   - right appends `1`;
7. for a single-symbol distribution, assign code `0`.

Tree traversal depth is bounded by the alphabet size, so recursion is acceptable. Keep it clear.

### 17.5 Codebook

Expose:

```csharp
public sealed class HuffmanCodebook
{
    public IReadOnlyDictionary<char, string> Codes { get; }

    public string GetCode(char symbol);
    public int GetCodeLength(char symbol);
}
```

Requirements:

- no empty code;
- only `0` and `1` characters;
- codebook symbols exactly match distribution symbols;
- report enumeration must sort by symbol or by requested report order, not dictionary insertion assumptions.

### 17.6 Validation

`HuffmanTreeValidator` must verify:

- all expected symbols are present exactly once;
- no unexpected symbols are present;
- all codes are non-empty;
- codes contain only `0` and `1`;
- no code is a prefix of another code.

A trie-based prefix validation is preferred over pairwise string comparison, although either is acceptable for 26 symbols.

---

## 18. Information-theoretic calculations

For each symbol `i`:

```text
p_i = weight_i / totalWeight
```

### 18.1 Entropy

Calculate Shannon entropy:

```text
H = -Σ p_i × log2(p_i)
```

Use:

```csharp
Math.Log2(probability)
```

### 18.2 Average Huffman code length

```text
L_h = Σ p_i × huffmanCodeLength_i
```

### 18.3 Average Morse mark count

A mark means one dot or one dash, with equal abstract cost:

```text
L_m = Σ p_i × morseMarkCount_i
```

This metric is not a bit count. Label it as `marks/symbol`.

### 18.4 Average intrinsic Morse timing

```text
T_m = Σ p_i × intrinsicMorseTiming_i
```

Label it as `timing units/symbol`.

This average excludes the three-unit inter-character gap because it is a symbol-code comparison. Full corpus message timing is reported separately.

### 18.5 Fixed-width code length

For `n` distinct symbols:

```text
fixedWidthBitsPerSymbol = ceil(log2(n))
```

For the English profile, `n = 26`, so the result is `5`.

For a corpus containing only one distinct letter, define fixed width as `1`, not `0`.

### 18.6 Total payload costs

For corpus mode:

```text
Huffman payload bits =
    Σ observedCount_i × huffmanCodeLength_i

Fixed-width payload bits =
    totalObservedLetters × fixedWidthBitsPerSymbol

Morse mark count =
    Σ observedCount_i × morseMarkCount_i
```

Calculate full Morse timing from the normalized corpus words, including character and word gaps.

For profile mode, total payload values are not meaningful because frequencies are normalized weights, not a real message. Report expected average values only and mark total-message fields as not applicable.

### 18.7 Efficiency and redundancy

Calculate:

```text
Huffman efficiency:
    entropy / averageHuffmanLength

Huffman redundancy:
    averageHuffmanLength - entropy

Huffman savings vs fixed width:
    1 - averageHuffmanLength / fixedWidthBitsPerSymbol

Morse mark overhead vs Huffman length:
    averageMorseMarks / averageHuffmanLength - 1
```

The Morse/Huffman overhead is only an abstract equal-symbol comparison and must be labelled accordingly.

Do not calculate a fake percentage comparing Morse timing units directly to Huffman bits.

### 18.8 Huffman correctness bounds

For a non-empty distribution, validate with an absolute floating-point
tolerance of `1e-12`. A lower bound is valid when
`entropy <= averageHuffmanLength + 1e-12`; the strict upper bound is valid when
`averageHuffmanLength < entropy + 1 + 1e-12`:

```text
entropy <= averageHuffmanLength
averageHuffmanLength < entropy + 1
```

A single-symbol distribution is the explicit special case:

```text
entropy = 0
averageHuffmanLength = 1
```

Do not fail analysis because the strict upper bound does not hold for that defensive special case.

---

## 19. Analysis models

### 19.1 Analysis mode

```csharp
public enum AnalysisMode
{
    Corpus = 0,
    Profile = 1
}
```

### 19.2 Request

Design `AnalysisRequest` so invalid combinations cannot be silently accepted.

It must contain enough data for:

- mode;
- distribution;
- optional corpus text summary;
- profile metadata;
- source display name.

A static factory approach is recommended:

```csharp
public sealed record AnalysisRequest
{
    public static AnalysisRequest ForCorpus(
        TextInputSummary text,
        string sourceName);

    public static AnalysisRequest ForProfile(
        FrequencyProfile profile,
        string sourceName);
}
```

### 19.3 Per-symbol result

`SymbolAnalysis` must include:

```csharp
public sealed record SymbolAnalysis(
    char Symbol,
    long Weight,
    double Probability,
    string MorseCode,
    int MorseMarkCount,
    int MorseIntrinsicTimingUnits,
    string HuffmanCode,
    int HuffmanBitLength);
```

### 19.4 Metrics

`EncodingMetrics` must include at least:

```csharp
public sealed record EncodingMetrics(
    double EntropyBitsPerSymbol,
    double AverageHuffmanBitsPerSymbol,
    double AverageMorseMarksPerSymbol,
    double AverageMorseTimingUnitsPerSymbol,
    int FixedWidthBitsPerSymbol,
    double HuffmanEfficiency,
    double HuffmanRedundancyBitsPerSymbol,
    double HuffmanSavingsVsFixedWidth,
    double MorseMarkOverheadVsHuffman);
```

### 19.5 Corpus message metrics

For corpus mode, include:

```csharp
public sealed record MorseMessageMetrics(
    long LetterCount,
    long WordCount,
    long MorseMarkCount,
    long MorseTimingUnits,
    long HuffmanPayloadBits,
    long FixedWidthPayloadBits);
```

### 19.6 Analysis result

`AnalysisResult` must include:

- mode;
- source name;
- profile metadata when applicable;
- text statistics when applicable;
- distribution;
- codebook;
- symbol rows;
- aggregate metrics;
- optional corpus message metrics;
- generated observations.

Do not store a generated timestamp. Reports must remain deterministic.

---

## 20. Analyzer behavior

`EncodingAnalyzer` must:

1. validate the request;
2. obtain its frequency distribution;
3. build the deterministic Huffman codebook;
4. validate the codebook;
5. generate a `SymbolAnalysis` row for every distribution symbol;
6. calculate all aggregate metrics;
7. calculate corpus message metrics when applicable;
8. validate Huffman bounds;
9. generate deterministic observations;
10. return an immutable `AnalysisResult`.

### Observation rules

Generate short observations from deterministic rules, not from natural-language AI.

Include observations such as:

- the most frequent symbol and its Morse and Huffman lengths;
- whether the most frequent symbol has a one-mark Morse code;
- Huffman average length relative to entropy;
- Huffman savings relative to fixed-width encoding;
- a warning that Morse marks are not equivalent to binary bits;
- a warning that dots and dashes have different physical duration;
- for corpus mode, ignored-character count when greater than zero.

Do not claim that Morse is a prefix-free binary code.

Do not claim that Huffman is universally better than Morse without stating the model.

---

## 21. Markdown report

### 21.1 API

Implement:

```csharp
public sealed class MarkdownReportWriter
{
    public string Write(
        AnalysisResult result,
        MarkdownReportOptions? options = null);
}
```

`MarkdownReportOptions` may contain:

```csharp
public sealed record MarkdownReportOptions(
    bool IncludeObservations = true,
    int DecimalPlaces = 4);
```

Accept decimal places from `2` through `8`.

When `IncludeObservations` is `false`, omit the entire `## Observations`
section, including its heading. The required structures below include that
section only when observations are enabled.

### 21.2 Determinism

The report must:

- use LF line endings;
- end with exactly one newline;
- use invariant culture;
- have no timestamp;
- have no machine-specific paths unless supplied as the logical source name;
- escape Markdown table cells;
- sort per-symbol rows by probability descending, then symbol ascending;
- use a consistent decimal format;
- use `N/A` for unavailable profile/corpus values.

### 21.3 Required report structure

For corpus mode:

```markdown
# Morse and Huffman Encoding Analysis

## Source

## Input statistics

## Summary

## Information-theoretic metrics

## Message payload comparison

## Per-symbol comparison

## Observations

## Methodology and limitations
```

For profile mode:

```markdown
# Morse and Huffman Encoding Analysis

## Source

## Profile

## Summary

## Information-theoretic metrics

## Per-symbol comparison

## Observations

## Methodology and limitations
```

### 21.4 Required summary fields

Include:

- analysis mode;
- number of distinct symbols;
- entropy;
- average Huffman bits per symbol;
- fixed-width bits per symbol;
- Huffman efficiency;
- Huffman redundancy;
- average Morse marks per symbol;
- average intrinsic Morse timing units per symbol.

### 21.5 Per-symbol table

Use:

```markdown
| Symbol | Weight | Probability | Morse | Marks | Morse timing | Huffman | Bits |
|---|---:|---:|---|---:|---:|---|---:|
```

Wrap Morse and Huffman codes in backticks.

Format probability as a percentage.

### 21.6 Corpus payload table

Use:

```markdown
| Metric | Total | Average per analyzed letter |
|---|---:|---:|
| Fixed-width binary | ... bits | ... bits |
| Huffman payload | ... bits | ... bits |
| Morse marks | ... marks | ... marks |
| Morse full timing | ... units | ... units |
```

Make it explicit below the table that units across rows are not interchangeable.

### 21.7 Methodology section

Always include concise explanations that:

- Huffman optimizes expected binary prefix-code length for the selected distribution;
- Morse dots and dashes have unequal duration;
- Morse requires timing gaps;
- Morse was designed for human operators and operational usability;
- the equal-cost mark comparison is an abstract metric;
- profile results describe expected averages, not an encoded message;
- codebook transmission overhead is excluded;
- the Huffman comparison assumes the decoder already knows the codebook.

---

## 22. CLI specification

### 22.1 Root command

Executable:

```text
morse
```

Description:

```text
Encode and decode International Morse code and compare Morse efficiency with Huffman coding.
```

Subcommands:

```text
encode
decode
analyze
```

Root execution without a subcommand must show help and return usage error code `2`.

`--help` and `--version` must use the standard `System.CommandLine` behavior.

### 22.2 Input-source rules

For `encode` and `decode`, support exactly one input source:

1. optional positional `text`;
2. `--input <path>`;
3. redirected standard input.

Resolution:

- positional text and `--input` together: usage error;
- positional text and redirected stdin together: use positional text;
- `--input` and redirected stdin together: use `--input`;
- no positional text, no `--input`, and stdin redirected: read stdin;
- no source and interactive stdin: usage error;
- input file not found: input error;
- a genuinely empty input (`Length == 0`) after reading: invalid data error;
- whitespace-only encode or decode input is passed to the core codec and
  succeeds with empty content;
- corpus analysis still fails with invalid data when normalization leaves no
  `A-Z` letters.

For `analyze`, use either:

- corpus input through the same input-source rules; or
- `--profile english`; or
- `--profile-file <path>`.

The following are mutually exclusive:

- corpus input;
- `--profile`;
- `--profile-file`.

### 22.3 Output rules

All commands support:

```text
--output <path>
```

Behavior:

- without `--output`, write the successful result to standard output;
- with `--output`, write UTF-8 without BOM and LF line endings;
- create the parent directory when it does not exist;
- overwrite an existing output file;
- never write normal command output to both stdout and a file;
- write diagnostics to stderr;
- do not add terminal colors;
- output files must end with exactly one newline for text and report output.

### 22.4 `encode`

Syntax:

```text
morse encode [text] [options]
```

Description:

```text
Encode plain text as International Morse code.
```

Options:

```text
-i, --input <path>                 Read plain text from a UTF-8 file.
-o, --output <path>                Write Morse code to a UTF-8 file.
-u, --unknown <behavior>           error, skip, or question-mark.
                                   Default: error.
```

Examples:

```bash
morse encode "SOS"
morse encode "Hello world"
morse encode --input samples/sample.txt
echo "HELLO" | morse encode
```

Successful stdout for:

```bash
morse encode "SOS"
```

must be:

```text
... --- ...
```

When `--unknown error` encounters unsupported input:

- print every error to stderr;
- produce no normal output;
- return exit code `3`.

When `skip` or `question-mark` is used:

- complete successfully;
- emit a concise warning to stderr when any symbol was skipped or replaced;
- return `0`.

### 22.5 `decode`

Syntax:

```text
morse decode [morse-text] [options]
```

Description:

```text
Decode International Morse code as plain text.
```

Options:

```text
-i, --input <path>                 Read Morse code from a UTF-8 file.
-o, --output <path>                Write decoded text to a UTF-8 file.
-u, --unknown <behavior>           error, skip, or question-mark.
                                   Default: error.
```

Examples:

```bash
morse decode "... --- ..."
morse decode ".... . .-.. .-.. --- / .-- --- .-. .-.. -.."
morse decode --input samples/sample.morse.txt
```

When `--unknown error` encounters invalid Morse:

- print every error to stderr;
- produce no normal output;
- return `3`.

### 22.6 `analyze`

Syntax:

```text
morse analyze [text] [options]
```

Description:

```text
Compare International Morse code with a deterministic Huffman code for an English-letter distribution.
```

Options:

```text
-i, --input <path>                 Analyze a UTF-8 corpus file.
-o, --output <path>                Write the Markdown report to a UTF-8 file.
-p, --profile <name>               Analyze a built-in profile.
                                   Supported value: english.
    --profile-file <path>          Analyze a custom JSON frequency profile.
    --decimal-places <number>      Decimal places in the Markdown report.
                                   Range: 2-8. Default: 4.
    --no-observations              Omit the observations section.
```

Examples:

```bash
morse analyze "THE QUICK BROWN FOX"
morse analyze --input samples/sample.txt --output artifacts/report.md
morse analyze --profile english
morse analyze --profile-file custom-frequency-profile.json
```

When analyzing corpus text:

- report ignored characters;
- fail if no `A-Z` letter remains;
- use the observed corpus distribution.

When analyzing `--profile english`:

- use the built-in source-defined profile;
- require no text input.

### 22.7 CLI enum parsing

Accept `question-mark` at the CLI and map it to `UnknownSymbolBehavior.QuestionMark`.

Input should be case-insensitive.

Do not expose the C# enum spelling `QuestionMark` as the only accepted CLI value.

### 22.8 Exit codes

Implement constants:

```csharp
public static class ExitCodes
{
    public const int Success = 0;
    public const int UnexpectedError = 1;
    public const int UsageError = 2;
    public const int InvalidData = 3;
    public const int InputOutputError = 4;
}
```

Meanings:

- `0`: successful operation;
- `1`: unexpected unhandled application failure;
- `2`: command-line usage or validation error;
- `3`: invalid source content or unsupported symbol under `error`;
- `4`: file or stream I/O failure.

Do not expose exception stack traces by default.

For an unexpected exception, print:

```text
error: An unexpected error occurred.
```

During development, tests may invoke lower-level methods directly to inspect exceptions.

---

## 23. CLI implementation design

### 23.1 `Program.cs`

Keep `Program.cs` minimal:

```csharp
return await CliApplication.RunAsync(args, CancellationToken.None);
```

### 23.2 `CliApplication`

Responsibilities:

- create root command;
- create and attach subcommands;
- parse and invoke;
- map expected errors to exit codes;
- use an injectable console abstraction for tests.

Recommended API:

```csharp
public static class CliApplication
{
    public static Task<int> RunAsync(
        string[] args,
        CancellationToken cancellationToken = default);

    internal static Task<int> RunAsync(
        string[] args,
        IAppConsole console,
        CancellationToken cancellationToken = default);
}
```

Avoid a global mutable console.

### 23.3 Console abstraction

`IAppConsole` must expose only what is needed:

```csharp
internal interface IAppConsole
{
    TextReader In { get; }
    TextWriter Out { get; }
    TextWriter Error { get; }
    bool IsInputRedirected { get; }
}
```

`PhysicalAppConsole` wraps `Console.In`, `Console.Out`, `Console.Error`, and `Console.IsInputRedirected`.

Tests use `TestAppConsole`.

### 23.4 Input resolver

`InputResolver` must:

- enforce source precedence and exclusivity;
- read a UTF-8 file asynchronously;
- read redirected stdin asynchronously;
- normalize CRLF/CR to LF after reading;
- reject an empty result;
- return a logical source label:
  - `command line`;
  - `standard input`;
  - supplied file path.

Do not trim plain-text content before encoding. The codec handles whitespace semantics.

### 23.5 Output writer

`OutputWriter` must:

- normalize line endings to LF;
- ensure exactly one final newline;
- write stdout or a file;
- create parent directories;
- use `new UTF8Encoding(encoderShouldEmitUTF8Identifier: false)`;
- pass cancellation tokens where the framework API supports them.

---

## 24. Command factory requirements

Each factory must create a `System.CommandLine.Command`, define its arguments and options, attach validation, and attach a command action.

Use the stable `System.CommandLine` 2.x API style:

```csharp
var command = new Command("encode", "Encode plain text as International Morse code.");

var textArgument = new Argument<string?>("text")
{
    Description = "Plain text to encode.",
    Arity = ArgumentArity.ZeroOrOne
};

var inputOption = new Option<FileInfo?>("--input", "-i")
{
    Description = "Read plain text from a UTF-8 file."
};

command.Arguments.Add(textArgument);
command.Options.Add(inputOption);

command.SetAction(async (parseResult, cancellationToken) =>
{
    // Resolve values and execute.
    return ExitCodes.Success;
});
```

Adapt signatures to the actual stable API when necessary, but keep command logic thin and testable.

Use option validators for:

- `--decimal-places` range;
- supported built-in profile name;
- invalid input-source combinations where accessible during parsing.

Application-level validation may supplement parser validation.

---

## 25. Sample files

### 25.1 `samples/sample.txt`

Use:

```text
Morse code gives short patterns to common letters.
Huffman coding builds an optimal binary prefix code for a measured distribution.
This project compares both models without pretending that dots, dashes, timing units, and bits are identical.
```

### 25.2 `samples/sample.morse.txt`

Encode this exact text:

```text
HELLO WORLD
```

The file content must be:

```text
.... . .-.. .-.. --- / .-- --- .-. .-.. -..
```

with one final LF.

### 25.3 `samples/expected-report.md`

Generate this file by running the implemented CLI against `samples/sample.txt`.

It is a checked-in golden sample, not a hand-maintained approximation.

The corresponding report test must regenerate the report in memory and compare it after normalizing LF line endings.

---

## 26. README requirements

`README.md` must include:

1. project summary;
2. distinction between Morse and Huffman;
3. feature list;
4. prerequisites;
5. build commands;
6. test commands;
7. encode examples;
8. decode examples;
9. corpus analysis example;
10. built-in English profile example;
11. report excerpt;
12. timing model;
13. explanation of entropy and average code length;
14. limitations;
15. project structure;
16. license;
17. data-source attribution.

Do not include performance claims without measurements.

Do not say that Huffman compresses the generated Morse text. It builds a comparison code for the same letter distribution.

---

## 27. Test strategy

Tests must be deterministic, isolated, and not depend on network access.

Use temporary directories only for I/O tests. Clean them up in `finally` or `IAsyncLifetime`.

### 27.1 Morse alphabet tests

Verify:

- exactly 26 letters exist;
- exactly 10 digits exist;
- all required punctuation exists;
- all Morse codes are unique;
- every code contains only `.` and `-`;
- encode and decode maps are exact inverses;
- lookup is successful for every supported symbol.

### 27.2 Encoding tests

Cover:

- empty string;
- whitespace-only string returns a successful empty result;
- one letter;
- lowercase conversion;
- all letters;
- all digits;
- punctuation;
- one word;
- multiple words;
- tabs;
- CRLF;
- repeated whitespace;
- leading and trailing whitespace;
- unsupported character with `Error`;
- unsupported character with `Skip`;
- unsupported character with `QuestionMark`;
- no duplicate word separators after skipped symbols;
- canonical output spacing.

Required examples:

```text
SOS => ... --- ...
HELLO WORLD => .... . .-.. .-.. --- / .-- --- .-. .-.. -..
A B => .- / -...
```

### 27.3 Decoding tests

Cover:

- empty string;
- whitespace-only string returns a successful empty result;
- one token;
- canonical SOS;
- multiple words;
- arbitrary whitespace between tokens;
- line breaks;
- leading slash;
- trailing slash;
- consecutive slash;
- exact malformed-separator recovery output and counters for `/ .-`, `.- /`,
  and `.- // -...` under `Error`, `Skip`, and `QuestionMark`;
- malformed-separator error token indexes;
- invalid characters in token;
- unknown dot/dash sequence;
- all three unknown behaviors;
- canonical uppercase output;
- round-trip all supported symbols where plain-text formatting is unambiguous.

### 27.4 Morse timing tests

Verify exact values:

```text
"."     => 1
"-"     => 3
".-"    => 5
"..."   => 5
"---"   => 11
```

Verify complete messages:

```text
"EE":
1 + 3 + 1 = 5 units

"E E":
1 + 7 + 1 = 9 units

"SOS":
5 + 3 + 11 + 3 + 5 = 27 units
```

Verify no trailing gap.

### 27.5 Frequency tests

Verify:

- corpus counts;
- uppercase normalization;
- probability sum approximately equals 1;
- zero counts are omitted;
- invalid negative or zero counts are rejected;
- checked overflow behavior;
- English profile total weight is `9999`;
- all 26 English letters are present.
- a two-symbol profile with weights `long.MaxValue - 1` and `1` preserves both
  values exactly and totals to `long.MaxValue`;
- fractional values are rejected for `weight`;
- integer weight overflow is rejected;
- checked total-weight overflow is rejected;
- percent scaling or rounding overflow is rejected;
- a positive percent value that rounds to zero is rejected.

### 27.6 Huffman tests

Verify:

- null or empty distribution rejection;
- two-symbol distribution;
- single-symbol defensive behavior gives code `0`;
- every code is non-empty;
- codes contain only `0` and `1`;
- result is prefix-free;
- same distribution yields exactly the same codebook repeatedly;
- equal-frequency distribution is deterministic;
- changing input dictionary insertion order does not change the result;
- weighted path length matches a known example.

Use this known distribution:

```text
A 45
B 13
C 12
D 16
E 9
F 5
```

Verify the total weighted path length equals `224` bits for 100 symbols. Do not require a specific code assignment where multiple optimal assignments exist unless the deterministic tie-break rules make it exact.

### 27.7 Analyzer tests

Verify:

- entropy is correct for equal two-symbol distribution: `1`;
- average Huffman length is `1` for equal two-symbol distribution;
- entropy bound holds for normal distributions;
- Huffman bounds use the absolute tolerance `1e-12`, including values close to
  each boundary;
- fixed-width length for 26 symbols is `5`;
- fixed-width length for one symbol is `1`;
- English profile produces one row per letter;
- probabilities sum to approximately `1`;
- all Morse fields match the alphabet;
- corpus totals equal direct independent calculations;
- profile mode has no message totals;
- corpus mode includes message totals;
- no invalid cross-unit percentage is present;
- observations are deterministic.

### 27.8 Report tests

Verify:

- section order;
- table headers;
- row sort order;
- invariant decimal separator;
- configurable decimal places;
- Markdown escaping;
- exactly one trailing LF;
- no `\r`;
- no timestamp;
- `N/A` where required;
- observations can be disabled;
- disabling observations removes the `## Observations` heading and content;
- golden sample matches.

### 27.9 CLI tests

Execute commands in-process using `TestAppConsole`.

Verify:

- root without subcommand returns `2`;
- encode success;
- decode success;
- analyze corpus success;
- analyze built-in profile success;
- output goes to stdout when no file is supplied;
- diagnostics go to stderr;
- no normal output occurs on invalid data;
- unknown behavior parsing is case-insensitive;
- positional input conflicts with `--input`;
- corpus input conflicts with `--profile`;
- missing file returns `4`;
- empty file returns `3`;
- whitespace-only encode and decode input succeeds and writes exactly one final
  LF with no other output content;
- whitespace-only corpus analysis returns `3`;
- malformed profile returns `3`;
- report output file is created;
- output parent directory is created;
- existing file is overwritten;
- all success files are UTF-8 without BOM;
- `--decimal-places 1` and `9` fail with `2`.

---

## 28. Acceptance criteria

The implementation is complete only when all of the following are true.

### Build

```bash
dotnet restore
dotnet build -c Release --no-restore
```

must complete with:

- zero errors;
- zero warnings.

### Tests

```bash
dotnet test -c Release --no-build
```

must pass all tests.

### Coverage

Run:

```bash
dotnet test -c Release \
  --collect:"XPlat Code Coverage"
```

No hard coverage threshold is required, but core algorithms and all CLI commands must be meaningfully covered.

### Functional checks

These commands must succeed:

```bash
dotnet run --project src/MorseHuffman.Cli -- encode "SOS"
```

Expected stdout:

```text
... --- ...
```

```bash
dotnet run --project src/MorseHuffman.Cli -- decode "... --- ..."
```

Expected stdout:

```text
SOS
```

```bash
dotnet run --project src/MorseHuffman.Cli -- \
  analyze --profile english --output artifacts/english-report.md
```

The report must exist and contain all 26 letters.

```bash
dotnet run --project src/MorseHuffman.Cli -- \
  analyze --input samples/sample.txt --output artifacts/sample-report.md
```

The report must contain corpus statistics and total message metrics.

### GitHub metadata

Apply the description from section 2 and every listed topic to the GitHub
repository with `gh repo edit`. Then run:

```bash
gh repo view --json description,repositoryTopics,visibility
```

The repository must be public, the description must match section 2 exactly,
and the topic set must contain every topic listed there.

---

## 29. Implementation sequence for Codex

Perform the work in this order.

### Phase 1 — Scaffold

1. Create repository files.
2. Create solution.
3. Create projects.
4. Add project references.
5. Add central package versions.
6. Configure code style, warnings, and UTF-8/LF behavior.
7. Confirm empty solution builds.

### Phase 2 — Morse domain

1. Implement the alphabet.
2. Validate code uniqueness.
3. Implement encode models.
4. Implement encoding.
5. Implement decode models.
6. Implement decoding.
7. Implement timing utilities.
8. Add and pass Morse tests.

### Phase 3 — Text and profile input

1. Implement analysis normalization.
2. Implement text summary.
3. Implement profile models.
4. Implement built-in English data.
5. Implement source-generated JSON loading.
6. Add and pass profile and normalization tests.

### Phase 4 — Huffman

1. Implement distribution.
2. Implement nodes and deterministic priority.
3. Implement tree builder.
4. Implement codebook.
5. Implement prefix validation.
6. Add and pass Huffman tests.

### Phase 5 — Analysis

1. Implement analysis request/result models.
2. Implement entropy and average calculations.
3. Implement corpus totals.
4. Implement deterministic observations.
5. Add and pass analyzer tests.

### Phase 6 — Reporting

1. Implement report options.
2. Implement Markdown escaping.
3. Implement deterministic report writer.
4. Add report tests.
5. Generate the sample expected report.

### Phase 7 — CLI

1. Implement console abstraction.
2. Implement input resolver.
3. Implement output writer.
4. Implement command factories.
5. Implement exit-code mapping.
6. Add CLI tests.

### Phase 8 — Documentation and validation

1. Complete README.
2. Add license.
3. Add samples.
4. Run formatter.
5. Run restore, build, tests, and coverage.
6. Run functional commands.
7. Apply and verify the GitHub description and topics with `gh`.
8. Review for TODOs, placeholders, accidental BOMs, and CRLF files.
9. Update `PLAN.md` only when implementation reality required a justified change.

---

## 30. Final Codex self-review checklist

Before considering the task complete, Codex must verify:

- [ ] No source file contains TODO, FIXME, NotImplementedException, or placeholder behavior.
- [ ] No runtime dependency other than System.CommandLine was added.
- [ ] Core does not reference System.CommandLine.
- [ ] Core does not access Console or files.
- [ ] All public collections are immutable from the caller's perspective.
- [ ] Huffman output is deterministic for equal frequencies.
- [ ] Huffman codes are prefix-free.
- [ ] Morse output spacing is canonical.
- [ ] Decoder uses `/` as the only word separator.
- [ ] Analysis uses only A-Z.
- [ ] Morse marks are never labelled as bits.
- [ ] Morse timing units are never compared directly to bits as a percentage.
- [ ] Report output is deterministic.
- [ ] JSON loading uses source-generated metadata and is trimming-compatible.
- [ ] UTF-8 output has no BOM.
- [ ] Generated text uses LF.
- [ ] Release build has no warnings.
- [ ] All tests pass.
- [ ] README commands match the implemented CLI.
- [ ] Sample report was generated by the implementation.
- [ ] GitHub visibility, description, and topics match section 2.

---

## 31. Initial prompt for Codex

Use this prompt after placing this `PLAN.md` in an empty repository:

```text
Implement the complete repository described in PLAN.md.

Treat PLAN.md as the authoritative implementation contract. Create every required project, source file, test, sample, configuration file, and document. Do not stop after scaffolding and do not leave TODOs, pseudo-code, placeholders, or NotImplementedException instances.

Use .NET 10 and the package versions specified in PLAN.md. Keep MorseHuffman.Core independent of Console, file I/O, and System.CommandLine. Ensure the Huffman implementation is deterministic, the generated Markdown report is reproducible, and all text files are UTF-8 without BOM with LF line endings.

Run restore, Release build, all tests, coverage collection, and the documented functional CLI checks. Apply and verify the required GitHub metadata. Fix every build warning and failing test before finishing.

At the end, summarize:
1. the implemented architecture;
2. the important algorithmic decisions;
3. commands executed;
4. test results;
5. GitHub metadata verification;
6. any justified deviations from PLAN.md.
```

---

## 32. Technical references

Use these as implementation references, not as text to copy:

- System.CommandLine overview:
  `https://learn.microsoft.com/dotnet/standard/commandline/`
- System.CommandLine package:
  `https://www.nuget.org/packages/System.CommandLine`
- .NET `PriorityQueue<TElement, TPriority>`:
  `https://learn.microsoft.com/dotnet/api/system.collections.generic.priorityqueue-2?view=net-10.0`
- International Morse recommendation:
  `https://www.itu.int/rec/R-REC-M.1677-1-200910-I/`
- Cornell English letter-frequency table:
  `https://pi.math.cornell.edu/~mec/2003-2004/cryptography/subs/frequencies.html`

When documentation and the installed stable package API differ, use the stable installed package API while preserving the behavior required by this plan.
