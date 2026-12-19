
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region place for your methods (4+)

        public string Reverse(string text, int start, int end)
        {
            if (text == null || start < 0 || end >= text.Length || start >= end)
                return text;

            char[] chars = text.ToCharArray();

            while (start < end)
            {
                char temp = chars[start];
                chars[start] = chars[end];
                chars[end] = temp;
                start++;
                end--;
            }

            return new string(chars);
        }

        public string AddSpaces(string input, int lineSize)
        {
            if (input == null)
                return null;

            string trimmed = input.Trim();

            if (trimmed.Length == 0 || trimmed.Length >= lineSize)
                return trimmed;

            string[] words = trimmed.Split(
                new[] { ' ' },
                StringSplitOptions.RemoveEmptyEntries
            );

            if (words.Length <= 1)
                return trimmed;

            int lettersLength = 0;

            for (int i = 0; i < words.Length; i++)
                lettersLength += words[i].Length;

            int gaps = words.Length - 1;
            int totalSpaces = lineSize - lettersLength;
            int baseSpaces = totalSpaces / gaps;
            int extraSpaces = totalSpaces % gaps;

            StringBuilder sb = new StringBuilder(lineSize);

            for (int i = 0; i < words.Length; i++)
            {
                sb.Append(words[i]);

                if (i < gaps)
                {
                    int spaces = baseSpaces + (i < extraSpaces ? 1 : 0);
                    sb.Append(' ', spaces);
                }
            }

            return sb.ToString();
        }

        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n < 0)
                return null;

            HashSet<char> used = new HashSet<char>(text);
            List<char> codes = new List<char>(n);

            for (int code = 32; code <= 126 && codes.Count < n; code++)
            {
                char c = (char)code;

                if (!used.Contains(c))
                    codes.Add(c);
            }

            return codes.ToArray();
        }

        public string[] GetWords(string text)
        {
            if (string.IsNullOrEmpty(text))
                return Array.Empty<string>();

            List<string> words = new List<string>();
            int i = 0;

            while (i < text.Length)
            {
                if (IsTokenChar(text[i]))
                {
                    int start = i;

                    while (i < text.Length && IsTokenChar(text[i]))
                        i++;

                    string candidate = text.Substring(start, i - start).Trim('-', '\'');

                    if (HasLetter(candidate) && !HasDigit(candidate))
                        words.Add(candidate);
                }
                else
                {
                    i++;
                }
            }

            return words.ToArray();
        }

        private static bool IsTokenChar(char c)
        {
            return char.IsLetterOrDigit(c) || c == '-' || c == '\'';
        }

        private static bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }

        private static bool HasLetter(string token)
        {
            for (int i = 0; i < token.Length; i++)
            {
                if (char.IsLetter(token[i]))
                    return true;
            }

            return false;
        }

        private static bool HasDigit(string token)
        {
            for (int i = 0; i < token.Length; i++)
            {
                if (char.IsDigit(token[i]))
                    return true;
            }

            return false;
        }

        private static int CountSyllables(string word)
        {
            const string vowels = "аеёиоуыэюяАЕЁИОУЫЭЮЯaeiouyAEIOUY";

            int count = 0;

            for (int i = 0; i < word.Length; i++)
            {
                if (vowels.IndexOf(word[i]) >= 0)
                    count++;
            }

            return count == 0 ? 1 : count;
        }

        private static int CountNonOverlapping(string text, string pair)
        {
            int count = 0;
            int idx = 0;

            while ((idx = text.IndexOf(pair, idx, StringComparison.Ordinal)) >= 0)
            {
                count++;
                idx += 2;
            }

            return count;
        }

        private static string FormatArticleSentences(char[] raw)
        {
            if (raw == null || raw.Length == 0)
                return string.Empty;

            StringBuilder sb = new StringBuilder(raw.Length);
            bool newLinePending = false;

            for (int i = 0; i < raw.Length; i++)
            {
                char c = raw[i];

                if (newLinePending)
                {
                    if (c == ' ' || c == '\r' || c == '\n' || c == '\t')
                        continue;

                    sb.Append('\n');
                    newLinePending = false;
                }

                sb.Append(c);

                if ((c == '.' || c == '!' || c == '?') &&
                    (i + 1 >= raw.Length || raw[i + 1] == ' ' ||
                     raw[i + 1] == '\r' || raw[i + 1] == '\n' ||
                     raw[i + 1] == '\t'))
                {
                    newLinePending = true;
                }
            }

            return sb.ToString().TrimEnd(' ', '\r', '\n');
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            if (string.IsNullOrEmpty(text))
                return null;

            answer = text;
            int i = 0;

            while (i < answer.Length)
            {
                if (IsWordChar(answer[i]))
                {
                    int start = i;

                    while (i < answer.Length && IsWordChar(answer[i]))
                        i++;

                    int left = start;
                    int right = i - 1;

                    while (left <= right &&
                           (answer[left] == '-' || answer[left] == '\''))
                        left++;

                    while (right >= left &&
                           (answer[right] == '-' || answer[right] == '\''))
                        right--;

                    if (left < right &&
                        HasLetter(answer.Substring(left, right - left + 1)))
                    {
                        answer = Reverse(answer, left, right);
                    }
                }
                else
                {
                    i++;
                }
            }

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            if (string.IsNullOrWhiteSpace(text) || lineSize <= 0)
                return null;

            string[] tokens = text.Split(
                new[] { ' ', '\t', '\r', '\n' },
                StringSplitOptions.RemoveEmptyEntries
            );

            if (tokens.Length == 0)
                return null;

            List<string> lines = new List<string>();
            StringBuilder current = new StringBuilder();

            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i];

                if (current.Length == 0)
                {
                    current.Append(token);
                }
                else if (current.Length + 1 + token.Length <= lineSize)
                {
                    current.Append(' ').Append(token);
                }
                else
                {
                    lines.Add(AddSpaces(current.ToString(), lineSize));
                    current.Clear();
                    current.Append(token);
                }
            }

            if (current.Length > 0)
                lines.Add(AddSpaces(current.ToString(), lineSize));

            answer = lines.ToArray();

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            if (string.IsNullOrEmpty(text) || n < 0)
                return null;

            if (n == 0 || text.Length < 2)
            {
                table = Array.Empty<(string, char)>();
                return text;
            }

            Dictionary<string, int> firstSeen = new Dictionary<string, int>();

            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string pair = text.Substring(i, 2);

                    if (!firstSeen.ContainsKey(pair))
                        firstSeen[pair] = i;
                }
            }

            string[] topPairs = firstSeen
                .Select(kv => new
                {
                    Pair = kv.Key,
                    Count = CountNonOverlapping(text, kv.Key),
                    FirstIndex = kv.Value
                })
                .OrderByDescending(x => x.Count)
                .ThenBy(x => x.FirstIndex)
                .Take(n)
                .Select(x => x.Pair)
                .ToArray();

            char[] codes = GetUnmatchedCodes(text, topPairs.Length);
            int actualCount = Math.Min(topPairs.Length, codes.Length);

            table = new (string, char)[actualCount];
            answer = text;

            for (int i = 0; i < actualCount; i++)
            {
                table[i] = (topPairs[i], codes[i]);
                answer = answer.Replace(topPairs[i], codes[i].ToString());
            }

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            if (string.IsNullOrEmpty(text))
                return null;

            string[] words = GetWords(text);

            if (words.Length == 0)
                return null;

            Dictionary<int, int> bySyllables = new Dictionary<int, int>();
            int maxSyllables = 0;

            for (int i = 0; i < words.Length; i++)
            {
                int syllables = CountSyllables(words[i]);

                if (syllables > maxSyllables)
                    maxSyllables = syllables;

                bySyllables[syllables] =
                    bySyllables.TryGetValue(syllables, out int c) ? c + 1 : 1;
            }

            answer = new int[maxSyllables, 2];

            for (int s = 1; s <= maxSyllables; s++)
            {
                answer[s - 1, 0] = s;
                answer[s - 1, 1] =
                    bySyllables.TryGetValue(s, out int c) ? c : 0;
            }

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            if (symbols == null)
                return 0;

            int articleCount = symbols.Length;
            texts = new string[articleCount];

            if (words == null || words.Length < articleCount)
            {
                string[][] resized = new string[articleCount][];

                if (words != null)
                    Array.Copy(words, resized, words.Length);

                words = resized;
            }

            for (int i = 0; i < articleCount; i++)
            {
                string articleText = FormatArticleSentences(symbols[i]);
                texts[i] = articleText;

                List<string> currentList = words[i] != null
                    ? new List<string>(words[i])
                    : new List<string>();

                HashSet<string> known = new HashSet<string>(currentList);

                string[] extracted = GetWords(articleText);

                for (int j = 0; j < extracted.Length; j++)
                {
                    string lower = extracted[j].ToLower();

                    if (known.Add(lower))
                    {
                        currentList.Add(lower);
                        answer++;
                    }
                }

                words[i] = currentList.ToArray();
            }

            return answer;
        }
    }
}
