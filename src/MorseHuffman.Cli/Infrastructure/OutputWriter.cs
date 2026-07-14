using System.Text;

namespace MorseHuffman.Cli.Infrastructure;

internal static class OutputWriter
{
    private static readonly UTF8Encoding Utf8WithoutBom = new(false);

    public static async Task WriteAsync(
        string value,
        FileInfo? outputFile,
        IAppConsole console,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(value);
        string normalized = EnsureFinalNewline(value);
        if (outputFile is null)
        {
            await console.Out.WriteAsync(normalized.AsMemory(), cancellationToken);
            return;
        }

        DirectoryInfo? directory = outputFile.Directory;
        if (directory is not null)
        {
            directory.Create();
        }

        await File.WriteAllTextAsync(outputFile.FullName, normalized, Utf8WithoutBom, cancellationToken);
    }

    private static string EnsureFinalNewline(string value)
    {
        string normalized = value.Replace("\r\n", "\n", StringComparison.Ordinal)
            .Replace('\r', '\n')
            .TrimEnd('\n');
        return normalized + '\n';
    }
}
