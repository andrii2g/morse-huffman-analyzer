namespace MorseHuffman.Cli.Infrastructure;

internal static class CliConsole
{
    public static Task ErrorAsync(IAppConsole console, string message) =>
        console.Error.WriteLineAsync($"error: {message}");

    public static Task WarningAsync(IAppConsole console, string message) =>
        console.Error.WriteLineAsync($"warning: {message}");
}
