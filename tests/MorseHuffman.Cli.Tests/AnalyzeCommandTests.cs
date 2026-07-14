using System.Text;

namespace MorseHuffman.Cli.Tests;

public sealed class AnalyzeCommandTests
{
    [Fact]
    public async Task BuiltInProfileProducesReport()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(["analyze", "--profile", "english"], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.Success, exitCode);
        Assert.Contains("# Morse and Huffman Encoding Analysis", console.OutText, StringComparison.Ordinal);
        Assert.Contains("| Z |", console.OutText, StringComparison.Ordinal);
    }

    [Fact]
    public async Task CorpusProducesMessageMetrics()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(["analyze", "AB BA"], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.Success, exitCode);
        Assert.Contains("## Message payload comparison", console.OutText, StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("9")]
    public async Task DecimalPlacesOutsideRangeReturnUsageError(string decimals)
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(
            ["analyze", "AB", "--decimal-places", decimals],
            console,
            TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.UsageError, exitCode);
    }

    [Fact]
    public async Task CorpusAndProfileConflict()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync(["analyze", "AB", "--profile", "english"], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.UsageError, exitCode);
    }

    [Fact]
    public async Task WhitespaceCorpusIsInvalidData()
    {
        TestAppConsole console = new(" \n", true);
        int exitCode = await CliApplication.RunAsync(["analyze"], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.InvalidData, exitCode);
    }

    [Fact]
    public async Task OutputFileIsCreatedWithoutBomAndOverwritten()
    {
        string directory = Path.Combine(Path.GetTempPath(), $"morse-tests-{Guid.NewGuid():N}");
        string path = Path.Combine(directory, "nested", "report.md");
        try
        {
            TestAppConsole firstConsole = new();
            int first = await CliApplication.RunAsync(
                ["analyze", "ABBA", "--output", path, "--no-observations"],
                firstConsole,
                TestContext.Current.CancellationToken);
            Assert.Equal(ExitCodes.Success, first);
            Assert.Empty(firstConsole.OutText);

            byte[] bytes = await File.ReadAllBytesAsync(path, TestContext.Current.CancellationToken);
            Assert.False(bytes.AsSpan().StartsWith(new byte[] { 0xEF, 0xBB, 0xBF }));
            string content = Encoding.UTF8.GetString(bytes);
            Assert.DoesNotContain('\r', content);
            Assert.DoesNotContain("## Observations", content, StringComparison.Ordinal);

            await File.WriteAllTextAsync(path, "old", TestContext.Current.CancellationToken);
            TestAppConsole secondConsole = new();
            int second = await CliApplication.RunAsync(["analyze", "AB", "--output", path], secondConsole, TestContext.Current.CancellationToken);
            Assert.Equal(ExitCodes.Success, second);
            Assert.DoesNotContain("old", await File.ReadAllTextAsync(path, TestContext.Current.CancellationToken), StringComparison.Ordinal);
        }
        finally
        {
            if (Directory.Exists(directory))
            {
                Directory.Delete(directory, true);
            }
        }
    }

    [Fact]
    public async Task RootWithoutSubcommandShowsHelpAndReturnsUsageError()
    {
        TestAppConsole console = new();
        int exitCode = await CliApplication.RunAsync([], console, TestContext.Current.CancellationToken);
        Assert.Equal(ExitCodes.UsageError, exitCode);
        Assert.Contains("Usage:", console.OutText + console.ErrorText, StringComparison.OrdinalIgnoreCase);
    }
}
