namespace MorseHuffman.Cli.Infrastructure;

internal interface IAppConsole
{
    TextReader In { get; }
    TextWriter Out { get; }
    TextWriter Error { get; }
    bool IsInputRedirected { get; }
}
