using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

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

            string[] words = trimmed.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (words.Length <= 1)
                return trimmed;

            int lettersLength = 0;
            for (int i = 0; i < words.Length; i++)
                lettersLength += words[i].Length;

            int gaps = words.Length - 1;
            int totalSpaces = lineSize - lettersLength;
            if (totalSpaces < gaps)
                return trimmed;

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

            if (n == 0)
                return Array.Empty<char>();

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
                if (IsWordChar(text[i]))
                {
                    int start = i;
                    while (i < text.Length && IsWordChar(text[i]))
                        i++;

                    string candidate = text.Substring(start, i - start).Trim('-', '\'');
                    if (HasLetter(candidate))
                        words.Add(candidate);
                }
                else
                {
                    i++;
                }
            }

            return words.ToArray();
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
                if (c == '.' || c == '!' || c == '?')
                    newLinePending = true;
            }

            return sb.ToString().TrimEnd(' ', '\r', '\n');
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (text == null)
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
                    while (left <= right && (answer[left] == '-' || answer[left] == '\''))
                        left++;
                    while (right >= left && (answer[right] == '-' || answer[right] == '\''))
                        right--;

                    if (left < right && HasLetter(answer.Substring(left, right - left + 1)))
                        answer = Reverse(answer, left, right);
                }
                else
                {
                    i++;
                }
            }

            answer = answer.TrimEnd('\r', '\n');
            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (string.IsNullOrWhiteSpace(text) || lineSize <= 0)
                return null;

            string[] tokens = text.Split(new[] { ' ', '\t', '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            if (tokens.Length == 0)
                return null;

            List<string> lines = new List<string>();
            List<string> currentWords = new List<string>();
            int currentLength = 0;

            for (int i = 0; i < tokens.Length; i++)
            {
                string token = tokens[i];
                if (token.Length > lineSize)
                    return null;

                int needed = currentWords.Count == 0 ? token.Length : currentLength + 1 + token.Length;
                if (needed <= lineSize)
                {
                    currentWords.Add(token);
                    currentLength = needed;
                }
                else
                {
                    string joined = string.Join(" ", currentWords);
                    lines.Add(currentWords.Count > 1 ? AddSpaces(joined, lineSize) : joined);
                    currentWords.Clear();
                    currentWords.Add(token);
                    currentLength = token.Length;
                }
            }

            if (currentWords.Count > 0)
                lines.Add(string.Join(" ", currentWords).TrimEnd());

            answer = lines.ToArray();
            // end

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (text == null || n < 0)
                return null;

            if (n == 0 || text.Length < 2)
            {
                table = Array.Empty<(string, char)>();
                return text;
            }

            Dictionary<string, (int count, int firstIndex)> freq = new Dictionary<string, (int, int)>();
            for (int i = 0; i < text.Length - 1; i++)
            {
                if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                {
                    string pair = text.Substring(i, 2);
                    if (freq.TryGetValue(pair, out var entry))
                        freq[pair] = (entry.count + 1, entry.firstIndex);
                    else
                        freq[pair] = (1, i);
                }
            }

            string[] topPairs = freq
                .OrderByDescending(kv => kv.Value.count)
                .ThenBy(kv => kv.Value.firstIndex)
                .Take(n)
                .Select(kv => kv.Key)
                .ToArray();

            char[] codes = GetUnmatchedCodes(text, topPairs.Length);
            int actualCount = codes == null ? 0 : Math.Min(topPairs.Length, codes.Length);

            table = new (string, char)[actualCount];
            Dictionary<string, char> map = new Dictionary<string, char>(actualCount);

            for (int i = 0; i < actualCount; i++)
            {
                table[i] = (topPairs[i], codes[i]);
                map[topPairs[i]] = codes[i];
            }

            StringBuilder sb = new StringBuilder(text.Length);
            int idx = 0;
            while (idx < text.Length)
            {
                if (idx < text.Length - 1)
                {
                    string pair = text.Substring(idx, 2);
                    if (map.TryGetValue(pair, out char code))
                    {
                        sb.Append(code);
                        idx += 2;
                        continue;
                    }
                }
                sb.Append(text[idx]);
                idx++;
            }

            answer = sb.ToString().TrimEnd('\r', '\n');
            // end

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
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

                bySyllables[syllables] = bySyllables.TryGetValue(syllables, out int c) ? c + 1 : 1;
            }

            answer = new int[maxSyllables, 2];
            for (int s = 1; s <= maxSyllables; s++)
            {
                answer[s - 1, 0] = s;
                answer[s - 1, 1] = bySyllables.TryGetValue(s, out int c) ? c : 0;
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            if (symbols == null)
                return 0;

            int articleCount = symbols.Length;
            texts = new string[articleCount];

            if (words == null || words.Length != articleCount)
            {
                string[][] resized = new string[articleCount][];
                if (words != null)
                    Array.Copy(words, resized, Math.Min(words.Length, articleCount));
                words = resized;
            }

            for (int i = 0; i < articleCount; i++)
            {
                string articleText = FormatArticleSentences(symbols[i]);
                texts[i] = articleText;

                List<string> currentList = new List<string>();
                HashSet<string> known = new HashSet<string>();

                if (words[i] != null)
                {
                    for (int k = 0; k < words[i].Length; k++)
                    {
                        string lowerOld = words[i][k].ToLower();
                        if (known.Add(lowerOld))
                            currentList.Add(lowerOld);
                    }
                }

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
            // end

            return answer;
        }
    }
}
