# Morse and Huffman Encoding Analysis

## Source

| Field | Value |
|---|---|
| Logical source | samples/sample.txt |
| Analysis mode | Corpus |

## Input statistics

| Metric | Value |
|---|---:|
| Original characters | 242 |
| Analyzed A-Z letters | 200 |
| Normalized words | 36 |
| Ignored non-whitespace characters | 6 |

## Summary

| Metric | Value |
|---|---:|
| Analysis mode | Corpus |
| Distinct symbols | 23 |
| Entropy | 4.1083 bits/symbol |
| Average Huffman length | 4.1450 bits/symbol |
| Fixed-width length | 5 bits/symbol |
| Huffman efficiency | 99.1136% |
| Huffman redundancy | 0.0367 bits/symbol |
| Average Morse marks | 2.5250 marks/symbol |
| Average intrinsic Morse timing | 6.1200 timing units/symbol |

## Information-theoretic metrics

| Metric | Value |
|---|---:|
| Entropy | 4.1083 bits/symbol |
| Average Huffman length | 4.1450 bits/symbol |
| Huffman redundancy | 0.0367 bits/symbol |
| Huffman savings vs fixed width | 17.1000% |
| Morse mark overhead vs Huffman (abstract equal-symbol cost) | -39.0832% |

## Message payload comparison

| Metric | Total | Average per analyzed letter |
|---|---:|---:|
| Fixed-width binary | 1000 bits | 5.0000 bits |
| Huffman payload | 829 bits | 4.1450 bits |
| Morse marks | 505 marks | 2.5250 marks |
| Morse full timing | 1961 units | 9.8050 units |

The units across these rows are not interchangeable.

## Per-symbol comparison

| Symbol | Weight | Probability | Morse | Marks | Morse timing | Huffman | Bits |
|---|---:|---:|---|---:|---:|---|---:|
| T | 22 | 11.0000% | `-` | 1 | 3 | `010` | 3 |
| E | 18 | 9.0000% | `.` | 1 | 1 | `1111` | 4 |
| I | 18 | 9.0000% | `..` | 2 | 3 | `000` | 3 |
| O | 17 | 8.5000% | `---` | 3 | 11 | `1110` | 4 |
| S | 16 | 8.0000% | `...` | 3 | 5 | `1101` | 4 |
| A | 13 | 6.5000% | `.-` | 2 | 5 | `1000` | 4 |
| N | 13 | 6.5000% | `-.` | 2 | 5 | `1001` | 4 |
| R | 13 | 6.5000% | `.-.` | 3 | 7 | `1010` | 4 |
| D | 12 | 6.0000% | `-..` | 3 | 7 | `0111` | 4 |
| M | 9 | 4.5000% | `--` | 2 | 7 | `0010` | 4 |
| C | 7 | 3.5000% | `-.-.` | 4 | 11 | `10111` | 5 |
| H | 7 | 3.5000% | `....` | 4 | 7 | `11000` | 5 |
| P | 6 | 3.0000% | `.--.` | 4 | 11 | `01101` | 5 |
| U | 6 | 3.0000% | `..-` | 3 | 7 | `10110` | 5 |
| B | 5 | 2.5000% | `-...` | 4 | 9 | `00110` | 5 |
| L | 5 | 2.5000% | `.-..` | 4 | 9 | `00111` | 5 |
| F | 4 | 2.0000% | `..-.` | 4 | 9 | `110010` | 6 |
| G | 4 | 2.0000% | `--.` | 3 | 9 | `110011` | 6 |
| J | 1 | 0.5000% | `.---` | 4 | 13 | `01100110` | 8 |
| V | 1 | 0.5000% | `...-` | 4 | 9 | `01100111` | 8 |
| W | 1 | 0.5000% | `.--` | 3 | 9 | `0110000` | 7 |
| X | 1 | 0.5000% | `-..-` | 4 | 11 | `0110001` | 7 |
| Y | 1 | 0.5000% | `-.--` | 4 | 13 | `0110010` | 7 |

## Observations

- Most frequent symbol: T (Morse 1 marks, Huffman 3 bits).
- The most frequent symbol has a one-mark Morse code.
- Huffman average length is 4.1450 bits/symbol versus 4.1083 bits/symbol of entropy.
- Huffman savings versus fixed width are 17.10%.
- Morse marks are not equivalent to binary bits.
- Dots and dashes have different physical duration.
- Ignored non-letter characters: 6.

## Methodology and limitations

Huffman coding minimizes expected binary prefix-code length for the selected distribution. The payload calculation assumes the decoder already knows the codebook, so codebook transmission overhead is excluded.

Morse is not a binary prefix code. Dots and dashes have unequal duration, and communication requires intra-character, inter-character, and inter-word timing gaps. The equal-cost mark comparison is an abstract metric only. Morse was designed for human operators and operational usability.

Profile results describe expected averages rather than an encoded message. Full message totals are therefore available only for corpus analysis.
