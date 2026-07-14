namespace MorseHuffman.Core.Huffman;

internal sealed class HuffmanNode
{
    private HuffmanNode(
        char? symbol,
        long weight,
        char minimumSymbol,
        long sequence,
        HuffmanNode? left,
        HuffmanNode? right)
    {
        Symbol = symbol;
        Weight = weight;
        MinimumSymbol = minimumSymbol;
        Sequence = sequence;
        Left = left;
        Right = right;
    }

    public char? Symbol { get; }
    public long Weight { get; }
    public char MinimumSymbol { get; }
    public long Sequence { get; }
    public HuffmanNode? Left { get; }
    public HuffmanNode? Right { get; }
    public bool IsLeaf => Symbol.HasValue;

    public static HuffmanNode Leaf(char symbol, long weight, long sequence)
    {
        if (weight <= 0)
        {
            throw new ArgumentException("Leaf weight must be positive.", nameof(weight));
        }

        return new HuffmanNode(symbol, weight, symbol, sequence, null, null);
    }

    public static HuffmanNode Parent(HuffmanNode left, HuffmanNode right, long sequence)
    {
        ArgumentNullException.ThrowIfNull(left);
        ArgumentNullException.ThrowIfNull(right);
        return new HuffmanNode(
            null,
            checked(left.Weight + right.Weight),
            left.MinimumSymbol < right.MinimumSymbol ? left.MinimumSymbol : right.MinimumSymbol,
            sequence,
            left,
            right);
    }
}
