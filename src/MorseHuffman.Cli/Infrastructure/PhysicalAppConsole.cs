namespace MorseHuffman.Cli.Infrastructure;

internal sealed class PhysicalAppConsole : IAppConsole
{
    public TextReader In => Console.In;
    public TextWriter Out => Console.Out;
    public TextWriter Error => Console.Error;
    public bool IsInputRedirected => Console.IsInputRedirected;
}
