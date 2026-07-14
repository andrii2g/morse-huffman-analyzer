namespace MorseHuffman.Core.Huffman;

internal readonly record struct HuffmanPriority(
    long Weight,
    int NodeKind,
    char MinimumSymbol,
    long Sequence) : IComparable<HuffmanPriority>
{
    public int CompareTo(HuffmanPriority other)
    {
        int result = Weight.CompareTo(other.Weight);
        if (result != 0)
        {
            return result;
        }

        result = NodeKind.CompareTo(other.NodeKind);
        if (result != 0)
        {
            return result;
        }

        result = MinimumSymbol.CompareTo(other.MinimumSymbol);
        return result != 0 ? result : Sequence.CompareTo(other.Sequence);
    }
}
