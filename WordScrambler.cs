using System.Globalization;
using System.Runtime.InteropServices;
using System.Text;

namespace Typo;

enum TypoLevel
{
    Light,
    Medium,
    Heavy
}

static class WordScrambler
{
    public static string Scramble(string text, TypoLevel level, Random random)
    {
        var output = new StringBuilder(text.Length);
        var word = new List<string>();
        var elements = StringInfo.GetTextElementEnumerator(text);
        var (minimumLength, chance) = level switch
        {
            TypoLevel.Light => (3, 0.35),
            TypoLevel.Medium => (3, 0.75),
            _ => (2, 1.0)
        };

        while (elements.MoveNext())
        {
            var element = elements.GetTextElement();
            if (Rune.TryGetRuneAt(element, 0, out var first) && Rune.IsLetter(first))
            {
                word.Add(element);
            }
            else
            {
                AppendWord();
                output.Append(element);
            }
        }

        AppendWord();
        return output.ToString();

        void AppendWord()
        {
            if (word.Count >= minimumLength && (chance == 1.0 || random.NextDouble() < chance))
            {
                var letters = CollectionsMarshal.AsSpan(word);
                switch (level)
                {
                    case TypoLevel.Light:
                        SwapNeighbors(letters, random);
                        break;
                    case TypoLevel.Medium:
                        if (letters.Length < 4 || !Shuffle(letters[1..^1], random))
                        {
                            SwapNeighbors(letters, random);
                        }
                        break;
                    case TypoLevel.Heavy:
                        Shuffle(letters, random);
                        break;
                }
            }

            foreach (var letter in word)
            {
                output.Append(letter);
            }

            word.Clear();
        }
    }

    private static bool Shuffle(Span<string> letters, Random random)
    {
        var original = letters.ToArray();
        random.Shuffle(letters);

        // A shuffle can land on the original order, especially with repeated letters.
        return !letters.SequenceEqual(original) || SwapNeighbors(letters, random);
    }

    private static bool SwapNeighbors(Span<string> letters, Random random)
    {
        var pairCount = letters.Length - 1;
        var firstPair = random.Next(pairCount);
        for (var offset = 0; offset < pairCount; offset++)
        {
            var left = (firstPair + offset) % pairCount;
            var right = left + 1;
            if (letters[left] != letters[right])
            {
                (letters[left], letters[right]) = (letters[right], letters[left]);
                return true;
            }
        }

        return false;
    }
}
