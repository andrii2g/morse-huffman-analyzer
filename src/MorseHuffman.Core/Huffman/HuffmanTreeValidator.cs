using MorseHuffman.Core.Analysis;

namespace MorseHuffman.Core.Huffman;

public static class HuffmanTreeValidator
{
    public static void Validate(HuffmanCodebook codebook, FrequencyDistribution distribution)
    {
        ArgumentNullException.ThrowIfNull(codebook);
        ArgumentNullException.ThrowIfNull(distribution);

        if (!codebook.Codes.Keys.Order().SequenceEqual(distribution.Counts.Keys.Order()))
        {
            throw new InvalidOperationException("Codebook symbols do not match the distribution.");
        }

        if (!IsPrefixFree(codebook.Codes))
        {
            throw new InvalidOperationException("Huffman codebook is not prefix-free.");
        }
    }

    public static bool IsPrefixFree(IReadOnlyDictionary<char, string> codes)
    {
        ArgumentNullException.ThrowIfNull(codes);
        TrieNode root = new();

        foreach (string code in codes.Values)
        {
            if (string.IsNullOrEmpty(code) || code.Any(static bit => bit is not '0' and not '1'))
            {
                return false;
            }

            TrieNode current = root;
            foreach (char bit in code)
            {
                if (current.Terminal)
                {
                    return false;
                }

                current = bit == '0'
                    ? current.Zero ??= new TrieNode()
                    : current.One ??= new TrieNode();
            }

            if (current.Terminal || current.Zero is not null || current.One is not null)
            {
                return false;
            }

            current.Terminal = true;
        }

        return codes.Count > 0;
    }

    private sealed class TrieNode
    {
        public TrieNode? Zero { get; set; }
        public TrieNode? One { get; set; }
        public bool Terminal { get; set; }
    }
}
