namespace MorseHuffman.Cli.Infrastructure;

internal sealed record ResolvedInput(string Content, string SourceName);

internal static class InputResolver
{
    public static async Task<ResolvedInput> ResolveAsync(
        string? positional,
        FileInfo? inputFile,
        IAppConsole console,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(console);
        if (positional is not null && inputFile is not null)
        {
            throw new UsageException("Positional input cannot be combined with --input.");
        }

        string content;
        string source;
        if (positional is not null)
        {
            content = positional;
            source = "command line";
        }
        else if (inputFile is not null)
        {
            content = await ReadFileAsync(inputFile, cancellationToken);
            source = inputFile.ToString();
        }
        else if (console.IsInputRedirected)
        {
            content = await console.In.ReadToEndAsync(cancellationToken);
            source = "standard input";
        }
        else
        {
            throw new UsageException("No input source was supplied.");
        }

        content = NormalizeLineEndings(content);
        if (content.Length == 0)
        {
            throw new InvalidDataException("Input is empty.");
        }

        return new ResolvedInput(content, source);
    }

    public static async Task<string> ReadFileAsync(FileInfo file, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        return NormalizeLineEndings(await File.ReadAllTextAsync(file.FullName, cancellationToken));
    }

    private static string NormalizeLineEndings(string value) =>
        value.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n');
}

internal sealed class UsageException(string message) : Exception(message);
