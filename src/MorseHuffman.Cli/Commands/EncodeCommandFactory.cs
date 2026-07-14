using System.CommandLine;
using MorseHuffman.Cli.Infrastructure;
using MorseHuffman.Cli.Options;
using MorseHuffman.Core.Morse;

namespace MorseHuffman.Cli.Commands;

internal static class EncodeCommandFactory
{
    public static Command Create(IAppConsole console)
    {
        Argument<string?> textArgument = new("text")
        {
            Description = "Plain text to encode.",
            Arity = ArgumentArity.ZeroOrOne
        };
        Option<FileInfo?> inputOption = new("--input", "-i")
        {
            Description = "Read plain text from a UTF-8 file."
        };
        Option<FileInfo?> outputOption = new("--output", "-o")
        {
            Description = "Write Morse code to a UTF-8 file."
        };
        Option<string?> unknownOption = new("--unknown", "-u")
        {
            Description = "Unknown symbol behavior: error, skip, or question-mark."
        };

        Command command = new("encode", "Encode plain text as International Morse code.");
        command.Arguments.Add(textArgument);
        command.Options.Add(inputOption);
        command.Options.Add(outputOption);
        command.Options.Add(unknownOption);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            return await CliApplication.ExecuteAsync(
                async () =>
                {
                    EncodeOptions options = new(
                        parseResult.GetValue(textArgument),
                        parseResult.GetValue(inputOption),
                        parseResult.GetValue(outputOption),
                        CliApplication.ParseUnknownBehavior(parseResult.GetValue(unknownOption)));
                    return await ExecuteAsync(options, console, cancellationToken);
                },
                console);
        });
        return command;
    }

    private static async Task<int> ExecuteAsync(
        EncodeOptions options,
        IAppConsole console,
        CancellationToken cancellationToken)
    {
        ResolvedInput input = await InputResolver.ResolveAsync(
            options.Text,
            options.Input,
            console,
            cancellationToken);
        MorseEncodeResult result = new MorseCodec().Encode(input.Content, options.UnknownBehavior);
        if (!result.Success)
        {
            foreach (MorseEncodeError error in result.Errors)
            {
                await CliConsole.ErrorAsync(console, $"character {error.CharacterIndex} ('{error.Character}'): {error.Message}");
            }

            return ExitCodes.InvalidData;
        }

        if (result.SkippedSymbolCount > 0)
        {
            await CliConsole.WarningAsync(console, $"Skipped {result.SkippedSymbolCount} unsupported symbol(s).");
        }

        if (result.ReplacedSymbolCount > 0)
        {
            await CliConsole.WarningAsync(console, $"Replaced {result.ReplacedSymbolCount} unsupported symbol(s) with question marks.");
        }

        await OutputWriter.WriteAsync(result.Morse, options.Output, console, cancellationToken);
        return ExitCodes.Success;
    }
}
