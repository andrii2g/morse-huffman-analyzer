using MorseHuffman.Cli.Infrastructure;

namespace MorseHuffman.Cli.Tests;

internal sealed class TestAppConsole(string input = "", bool isInputRedirected = false) : IAppConsole
{
    private readonly StringWriter _out = new();
    private readonly StringWriter _error = new();

    public TextReader In { get; } = new StringReader(input);
    public TextWriter Out => _out;
    public TextWriter Error => _error;
    public bool IsInputRedirected { get; } = isInputRedirected;
    public string OutText => _out.ToString();
    public string ErrorText => _error.ToString();
}
