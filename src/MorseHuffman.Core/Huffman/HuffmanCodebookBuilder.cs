using MorseHuffman.Core.Analysis;

namespace MorseHuffman.Core.Huffman;

public sealed class HuffmanCodebookBuilder
{
    public HuffmanCodebook Build(FrequencyDistribution distribution)
    {
        ArgumentNullException.ThrowIfNull(distribution);
        PriorityQueue<HuffmanNode, HuffmanPriority> queue = new();
        long sequence = 0;

        foreach ((char symbol, long weight) in distribution.Counts.OrderBy(static pair => pair.Key))
        {
            HuffmanNode leaf = HuffmanNode.Leaf(symbol, weight, sequence);
            queue.Enqueue(leaf, CreatePriority(leaf));
            sequence = checked(sequence + 1);
        }

        while (queue.Count > 1)
        {
            HuffmanNode left = queue.Dequeue();
            HuffmanNode right = queue.Dequeue();
            HuffmanNode parent = HuffmanNode.Parent(left, right, sequence);
            queue.Enqueue(parent, CreatePriority(parent));
            sequence = checked(sequence + 1);
        }

        HuffmanNode root = queue.Dequeue();
        Dictionary<char, string> codes = [];
        BuildCodes(root, string.Empty, codes);
        HuffmanCodebook codebook = new(codes);
        HuffmanTreeValidator.Validate(codebook, distribution);
        return codebook;
    }

    private static HuffmanPriority CreatePriority(HuffmanNode node) => new(
        node.Weight,
        node.IsLeaf ? 0 : 1,
        node.MinimumSymbol,
        node.Sequence);

    private static void BuildCodes(HuffmanNode node, string prefix, Dictionary<char, string> codes)
    {
        if (node.IsLeaf)
        {
            codes.Add(node.Symbol!.Value, prefix.Length == 0 ? "0" : prefix);
            return;
        }

        BuildCodes(node.Left!, prefix + '0', codes);
        BuildCodes(node.Right!, prefix + '1', codes);
    }
}
