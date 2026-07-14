namespace MorseHuffman.Cli.Tests;

public sealed class DecodeCommandTests
{
    [Fact]
    public async Task DecodeWritesPlainText()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(["decode", "... --- ..."], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.Success, exitCode);
        Assert.Equal("SOS\n", console.OutText);
    }

    [Fact]
    public async Task MalformedSeparatorProducesNoNormalOutput()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(["decode", "/ .-"], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.InvalidData, exitCode);
        Assert.Empty(console.OutText);
        Assert.Contains("token 0", console.ErrorText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task QuestionMarkRecoveryNormalizesDuplicateSlash()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(
            ["decode", ".- // -...", "--unknown", "question-mark"],
            console,
            TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.Success, exitCode);
        Assert.Equal("A B\n", console.OutText);
        Assert.Contains("warning:", console.ErrorText, StringComparison.Ordinal);
    }
}
