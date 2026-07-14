namespace MorseHuffman.Cli.Tests;

public sealed class EncodeCommandTests
{
    [Fact]
    public async Task EncodeWritesCanonicalMorseToStdout()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(["encode", "SOS"], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.Success, exitCode);
        Assert.Equal("... --- ...\n", console.OutText);
        Assert.Empty(console.ErrorText);
    }

    [Fact]
    public async Task UnsupportedCharacterProducesNoNormalOutput()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(["encode", "A#"], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.InvalidData, exitCode);
        Assert.Empty(console.OutText);
        Assert.Contains("error:", console.ErrorText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UnknownBehaviorIsCaseInsensitive()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(
            ["encode", "A#", "--unknown", "QUESTION-MARK"],
            console,
            TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.Success, exitCode);
        Assert.Equal(".- ..--..\n", console.OutText);
        Assert.Contains("warning:", console.ErrorText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task PositionalInputConflictsWithFileInput()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(["encode", "A", "--input", "x.txt"], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.UsageError, exitCode);
    }

    [Fact]
    public async Task RedirectedWhitespaceProducesOnlyFinalNewline()
    {
        TestAppConsole console = new(" \t\n", true);
        int exitCode = await CliApplication.RunAsync(["encode"], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.Success, exitCode);
        Assert.Equal("\n", console.OutText);
    }

    [Fact]
    public async Task MissingInputFileReturnsIoError()
    {
        TestAppConsole console = new();
        string path = Path.Combine(Path.GetTempPath(), Guid.NewGuid() + ".txt");
        int exitCode = await CliApplication.RunAsync(["encode", "--input", path], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.InputOutputError, exitCode);
    }
}
