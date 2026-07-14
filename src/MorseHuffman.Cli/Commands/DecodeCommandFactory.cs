using System.CommandLine;
using MorseHuffman.Cli.Infrastructure;
using MorseHuffman.Cli.Options;
using MorseHuffman.Core.Morse;

namespace MorseHuffman.Cli.Commands;

internal static class DecodeCommandFactory
{
    public static Command Create(IAppConsole console)
    {
        Argument<string?> textArgument = new("morse-text")
        {
            Description = "Morse code to decode.",
            Arity = ArgumentArity.ZeroOrOne
        };
        Option<FileInfo?> inputOption = new("--input", "-i")
        {
            Description = "Read Morse code from a UTF-8 file."
        };
        Option<FileInfo?> outputOption = new("--output", "-o")
        {
            Description = "Write decoded text to a UTF-8 file."
        };
        Option<string?> unknownOption = new("--unknown", "-u")
        {
            Description = "Unknown token behavior: error, skip, or question-mark."
        };

        Command command = new("decode", "Decode International Morse code as plain text.");
        command.Arguments.Add(textArgument);
        command.Options.Add(inputOption);
        command.Options.Add(outputOption);
        command.Options.Add(unknownOption);
        command.SetAction(async (parseResult, cancellationToken) =>
        {
            return await CliApplication.ExecuteAsync(
                async () =>
                {
                    DecodeOptions options = new(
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
        DecodeOptions options,
        IAppConsole console,
        CancellationToken cancellationToken)
    {
        ResolvedInput input = await InputResolver.ResolveAsync(
            options.Text,
            options.Input,
            console,
            cancellationToken);
        MorseDecodeResult result = new MorseCodec().Decode(input.Content, options.UnknownBehavior);
        if (!result.Success)
        {
            foreach (MorseDecodeError error in result.Errors)
            {
                await CliConsole.ErrorAsync(console, $"token {error.TokenIndex} ('{error.Token}'): {error.Message}");
            }

            return ExitCodes.InvalidData;
        }

        if (result.SkippedTokenCount > 0)
        {
            await CliConsole.WarningAsync(console, $"Skipped {result.SkippedTokenCount} invalid token(s).");
        }

        if (result.ReplacedTokenCount > 0)
        {
            await CliConsole.WarningAsync(console, $"Recovered {result.ReplacedTokenCount} invalid token(s).");
        }

        await OutputWriter.WriteAsync(result.Text, options.Output, console, cancellationToken);
        return ExitCodes.Success;
    }
}
