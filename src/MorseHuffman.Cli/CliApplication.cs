using System.CommandLine;
using System.CommandLine.Invocation;
using MorseHuffman.Cli.Commands;
using MorseHuffman.Cli.Infrastructure;
using MorseHuffman.Core.Morse;

namespace MorseHuffman.Cli;

public static class CliApplication
{
    public static Task<int> RunAsync(
        string[] args,
        CancellationToken cancellationToken = default) =>
        RunAsync(args, new PhysicalAppConsole(), cancellationToken);

    internal static async Task<int> RunAsync(
        string[] args,
        IAppConsole console,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(args);
        ArgumentNullException.ThrowIfNull(console);
        RootCommand root = CreateRootCommand(console);
        InvocationConfiguration configuration = new()
        {
            Output = console.Out,
            Error = console.Error
        };

        if (args.Length == 0)
        {
            await root.Parse(["--help"]).InvokeAsync(configuration, cancellationToken);
            return ExitCodes.UsageError;
        }

        ParseResult parseResult = root.Parse(args);
        int exitCode = await parseResult.InvokeAsync(configuration, cancellationToken);
        return parseResult.Errors.Count > 0 ? ExitCodes.UsageError : exitCode;
    }

    internal static async Task<int> ExecuteAsync(Func<Task<int>> operation, IAppConsole console)
    {
        try
        {
            return await operation();
        }
        catch (UsageException exception)
        {
            await CliConsole.ErrorAsync(console, exception.Message);
            return ExitCodes.UsageError;
        }
        catch (IOException exception)
        {
            await CliConsole.ErrorAsync(console, exception.Message);
            return ExitCodes.InputOutputError;
        }
        catch (UnauthorizedAccessException exception)
        {
            await CliConsole.ErrorAsync(console, exception.Message);
            return ExitCodes.InputOutputError;
        }
        catch (ArgumentException exception)
        {
            await CliConsole.ErrorAsync(console, exception.Message);
            return ExitCodes.InvalidData;
        }
        catch (OverflowException exception)
        {
            await CliConsole.ErrorAsync(console, exception.Message);
            return ExitCodes.InvalidData;
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception)
        {
            await CliConsole.ErrorAsync(console, "An unexpected error occurred.");
            return ExitCodes.UnexpectedError;
        }
    }

    internal static UnknownSymbolBehavior ParseUnknownBehavior(string? value)
    {
        if (string.IsNullOrEmpty(value) || value.Equals("error", StringComparison.OrdinalIgnoreCase))
        {
            return UnknownSymbolBehavior.Error;
        }

        if (value.Equals("skip", StringComparison.OrdinalIgnoreCase))
        {
            return UnknownSymbolBehavior.Skip;
        }

        if (value.Equals("question-mark", StringComparison.OrdinalIgnoreCase) ||
            value.Equals("questionmark", StringComparison.OrdinalIgnoreCase))
        {
            return UnknownSymbolBehavior.QuestionMark;
        }

        throw new UsageException("--unknown must be error, skip, or question-mark.");
    }

    private static RootCommand CreateRootCommand(IAppConsole console)
    {
        RootCommand root = new("Encode and decode International Morse code and compare Morse efficiency with Huffman coding.");
        root.Subcommands.Add(EncodeCommandFactory.Create(console));
        root.Subcommands.Add(DecodeCommandFactory.Create(console));
        root.Subcommands.Add(AnalyzeCommandFactory.Create(console));
        return root;
    }
}
