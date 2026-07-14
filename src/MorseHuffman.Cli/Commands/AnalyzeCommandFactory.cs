using System.CommandLine;
using MorseHuffman.Cli.Infrastructure;
using MorseHuffman.Cli.Options;
using MorseHuffman.Core.Analysis;
using MorseHuffman.Core.Profiles;
using MorseHuffman.Core.Reporting;
using MorseHuffman.Core.Text;

namespace MorseHuffman.Cli.Commands;

internal static class AnalyzeCommandFactory
{
    public static Command Create(IAppConsole console)
    {
        Argument<string?> textArgument = new("text")
        {
            Description = "Corpus text to analyze.",
            Arity = ArgumentArity.ZeroOrOne
        };
        Option<FileInfo?> inputOption = new("--input", "-i") { Description = "Analyze a UTF-8 corpus file." };
        Option<FileInfo?> outputOption = new("--output", "-o") { Description = "Write the Markdown report to a UTF-8 file." };
        Option<string?> profileOption = new("--profile", "-p") { Description = "Analyze a built-in profile: english." };
        Option<FileInfo?> profileFileOption = new("--profile-file") { Description = "Analyze a custom JSON frequency profile." };
        Option<int> decimalsOption = new("--decimal-places")
        {
            Description = "Decimal places in the report (2-8).",
            DefaultValueFactory = _ => 4
        };
        Option<bool> noObservationsOption = new("--no-observations") { Description = "Omit the observations section." };

        Command command = new("analyze", "Compare International Morse code with a deterministic Huffman code for an English-letter distribution.");
        command.Arguments.Add(textArgument);
        command.Options.Add(inputOption);
        command.Options.Add(outputOption);
        command.Options.Add(profileOption);
        command.Options.Add(profileFileOption);
        command.Options.Add(decimalsOption);
        command.Options.Add(noObservationsOption);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            AnalyzeOptions options = new(
                parseResult.GetValue(textArgument),
                parseResult.GetValue(inputOption),
                parseResult.GetValue(outputOption),
                parseResult.GetValue(profileOption),
                parseResult.GetValue(profileFileOption),
                parseResult.GetValue(decimalsOption),
                parseResult.GetValue(noObservationsOption));
            return await CliApplication.ExecuteAsync(
                () => ExecuteAsync(options, console, cancellationToken),
                console);
        });
        return command;
    }

    private static async Task<int> ExecuteAsync(
        AnalyzeOptions options,
        IAppConsole console,
        CancellationToken cancellationToken)
    {
        if (options.DecimalPlaces is < 2 or > 8)
        {
            throw new UsageException("--decimal-places must be between 2 and 8.");
        }

        int explicitSources = (options.Text is null ? 0 : 1) +
            (options.Input is null ? 0 : 1) +
            (options.Profile is null ? 0 : 1) +
            (options.ProfileFile is null ? 0 : 1);
        if (explicitSources > 1)
        {
            throw new UsageException("Corpus input, --profile, and --profile-file are mutually exclusive.");
        }

        AnalysisRequest request;
        if (options.Profile is not null)
        {
            if (!options.Profile.Equals("english", StringComparison.OrdinalIgnoreCase))
            {
                throw new UsageException("The only supported built-in profile is 'english'.");
            }

            request = AnalysisRequest.ForProfile(BuiltInFrequencyProfiles.English, "built-in profile: english");
        }
        else if (options.ProfileFile is not null)
        {
            string json = await InputResolver.ReadFileAsync(options.ProfileFile, cancellationToken);
            if (json.Length == 0)
            {
                throw new InvalidDataException("Profile file is empty.");
            }

            request = AnalysisRequest.ForProfile(
                FrequencyProfileLoader.Load(json),
                options.ProfileFile.ToString());
        }
        else
        {
            ResolvedInput input = await InputResolver.ResolveAsync(
                options.Text,
                options.Input,
                console,
                cancellationToken);
            request = AnalysisRequest.ForCorpus(
                AnalysisTextNormalizer.Normalize(input.Content),
                input.SourceName);
        }

        AnalysisResult result = new EncodingAnalyzer().Analyze(request);
        string report = new MarkdownReportWriter().Write(
            result,
            new MarkdownReportOptions(!options.NoObservations, options.DecimalPlaces));
        await OutputWriter.WriteAsync(report, options.Output, console, cancellationToken);
        return ExitCodes.Success;
    }
}
