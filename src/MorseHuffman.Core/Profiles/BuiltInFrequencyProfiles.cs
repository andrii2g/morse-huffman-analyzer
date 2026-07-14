namespace MorseHuffman.Core.Profiles;

public static class BuiltInFrequencyProfiles
{
    public static FrequencyProfile English { get; } = new(
        "english-cornell-40000-words",
        "English letter frequency - Cornell 40,000-word sample",
        "Relative frequencies for A-Z based on a sample of 40,000 English words.",
        "https://pi.math.cornell.edu/~mec/2003-2004/cryptography/subs/frequencies.html",
        "percent",
        [
            new('A', 812), new('B', 149), new('C', 271), new('D', 432), new('E', 1202),
            new('F', 230), new('G', 203), new('H', 592), new('I', 731), new('J', 10),
            new('K', 69), new('L', 398), new('M', 261), new('N', 695), new('O', 768),
            new('P', 182), new('Q', 11), new('R', 602), new('S', 628), new('T', 910),
            new('U', 288), new('V', 111), new('W', 209), new('X', 17), new('Y', 211),
            new('Z', 7)
        ]);

    public static FrequencyProfile Get(string name)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        return name.Equals("english", StringComparison.OrdinalIgnoreCase)
            ? English
            : throw new ArgumentException($"Unknown built-in profile '{name}'.", nameof(name));
    }
}
