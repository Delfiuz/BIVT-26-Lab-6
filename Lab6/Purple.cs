using System;
using System.Collections.Generic;
using System.Text;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)

        // uno
        public string Reverse(string text, int start, int end)
        {
            if (text == null || start < 0 || end >= text.Length || start > end)
                return null;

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

        private bool IsWordChar(char c)
        {
            return char.IsLetter(c) || c == '-' || c == '\'';
        }

        private bool HasLetter(string s)
        {
            for (int i = 0; i < s.Length; i++)
            {
                if (char.IsLetter(s[i]))
                    return true;
            }
            return false;
        }

        // dos
        public string AddSpaces(string input, int lineSize)
        {
            if (input == null || lineSize <= 0)
                return null;

            string[] words = input.Split(' ', StringSplitOptions.RemoveEmptyEntries);
            if (words.Length == 0)
                return string.Empty;

            if (words.Length == 1)
                return words[0].Length <= lineSize ? words[0] : null;

            int wordsLength = 0;
            for (int i = 0; i < words.Length; i++)
                wordsLength += words[i].Length;

            int gaps = words.Length - 1;
            if (wordsLength + gaps > lineSize)
                return null;

            int totalSpaces = lineSize - wordsLength;
            int baseSpaces = totalSpaces / gaps;
            int extraSpaces = totalSpaces % gaps;

            StringBuilder sb = new StringBuilder(lineSize);
            sb.Append(words[0]);

            for (int i = 1; i < words.Length; i++)
            {
                int spacesToAdd = baseSpaces + (i <= extraSpaces ? 1 : 0);
                sb.Append(' ', spacesToAdd);
                sb.Append(words[i]);
            }

            return sb.ToString();
        }

        // tres
        public char[] GetUnmatchedCodes(string text, int n)
        {
            if (text == null || n < 0)
                return null;

            if (n == 0)
                return new char[0];

            List<char> codes = new List<char>(n);
            for (int code = 32; code <= 126 && codes.Count < n; code++)
            {
                char candidate = (char)code;
                if (!text.Contains(candidate))
                    codes.Add(candidate);
            }

            return codes.Count == n ? codes.ToArray() : null;
        }

        // cuatro
        public string[] GetWords(string text)
        {
            if (text == null)
                return null;

            List<string> words = new List<string>();
            int i = 0;

            while (i < text.Length)
            {
                if (IsWordChar(text[i]))
                {
                    int start = i;
                    while (i < text.Length && IsWordChar(text[i]))
                        i++;

                    string token = text.Substring(start, i - start).Trim('-', '\'');
                    if (token.Length > 0 && HasLetter(token))
                        words.Add(token);
                }
                else
                {
                    i++;
                }
            }

            return words.ToArray();
        }

        private int CountSyllables(string word)
        {
            const string vowels = "аеёиоуыэюяaeiouyАЕЁИОУЫЭЮЯAEIOUY";
            int count = 0;

            for (int i = 0; i < word.Length; i++)
            {
                if (vowels.IndexOf(word[i]) >= 0)
                    count++;
            }

            return count == 0 ? 1 : count;
        }

        // cinco
        private string ReconstructArticle(char[] chars)
        {
            List<string> sentences = new List<string>();
            StringBuilder current = new StringBuilder();
            int i = 0;

            while (i < chars.Length)
            {
                char c = chars[i];
                current.Append(c);

                if (c == '.' || c == '!' || c == '?')
                {
                    i++;
                    while (i < chars.Length && (chars[i] == '.' || chars[i] == '!' || chars[i] == '?'))
                    {
                        current.Append(chars[i]);
                        i++;
                    }

                    string sentence = current.ToString().Trim(' ');
                    if (sentence.Length > 0)
                        sentences.Add(sentence);

                    current.Clear();
                }
                else
                {
                    i++;
                }
            }

            string tail = current.ToString().Trim(' ');
            if (tail.Length > 0)
                sentences.Add(tail);

            return string.Join("\n", sentences);
        }

        private int UpdateArticleWords(string articleText, ref string[] existingWords)
        {
            List<string> uniqueWords = new List<string>();
            HashSet<string> seen = new HashSet<string>();

            if (existingWords != null)
            {
                for (int i = 0; i < existingWords.Length; i++)
                {
                    if (string.IsNullOrWhiteSpace(existingWords[i]))
                        continue;

                    string normalized = existingWords[i].Trim().ToLower();
                    if (normalized.Length > 0 && seen.Add(normalized))
                        uniqueWords.Add(normalized);
                }
            }

            string[] extracted = GetWords(articleText);
            int addedCount = 0;

            if (extracted != null)
            {
                for (int i = 0; i < extracted.Length; i++)
                {
                    string lower = extracted[i].ToLower();
                    if (seen.Add(lower))
                    {
                        uniqueWords.Add(lower);
                        addedCount++;
                    }
                }
            }

            existingWords = uniqueWords.ToArray();
            return addedCount;
        }

        #endregion

        public string Task1(string text)
        {
            string answer = null;

            // code here
            if (text != null)
            {
                string current = text;
                int i = 0;

                while (i < current.Length)
                {
                    if (IsWordChar(current[i]))
                    {
                        int start = i;
                        while (i < current.Length && IsWordChar(current[i]))
                            i++;

                        int end = i - 1;
                        if (HasLetter(current.Substring(start, end - start + 1)))
                            current = Reverse(current, start, end);
                    }
                    else
                    {
                        i++;
                    }
                }

                answer = current;
            }
            // end

            return answer;
        }

        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;

            // code here
            if (text != null && lineSize > 0)
            {
                string[] words = text.Split(' ', StringSplitOptions.RemoveEmptyEntries);
                if (words.Length == 0)
                {
                    answer = new string[0];
                }
                else
                {
                    List<string> lines = new List<string>();
                    List<string> currentLine = new List<string>();
                    int currentLength = 0;
                    bool valid = true;

                    for (int i = 0; i < words.Length; i++)
                    {
                        string word = words[i];
                        if (word.Length > lineSize)
                        {
                            valid = false;
                            break;
                        }

                        if (currentLine.Count == 0)
                        {
                            currentLine.Add(word);
                            currentLength = word.Length;
                        }
                        else if (currentLength + 1 + word.Length <= lineSize)
                        {
                            currentLine.Add(word);
                            currentLength += 1 + word.Length;
                        }
                        else
                        {
                            string formatted = AddSpaces(string.Join(" ", currentLine), lineSize);
                            if (formatted == null)
                            {
                                valid = false;
                                break;
                            }

                            lines.Add(formatted);
                            currentLine.Clear();
                            currentLine.Add(word);
                            currentLength = word.Length;
                        }
                    }

                    if (valid && currentLine.Count > 0)
                    {
                        string lastFormatted = AddSpaces(string.Join(" ", currentLine), lineSize);
                        if (lastFormatted == null)
                            valid = false;
                        else
                            lines.Add(lastFormatted);
                    }

                    if (valid)
                        answer = lines.ToArray();
                }
            }
            // end

            return answer;
        }

        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here
            if (text != null && n >= 0)
            {
                if (n == 0)
                {
                    table = new (string, char)[0];
                    answer = text;
                }
                else
                {
                    char[] codes = GetUnmatchedCodes(text, n);
                    if (codes != null)
                    {
                        Dictionary<string, (int Count, int FirstIndex)> stats = new Dictionary<string, (int, int)>();
                        for (int i = 0; i < text.Length - 1; i++)
                        {
                            if (char.IsLetter(text[i]) && char.IsLetter(text[i + 1]))
                            {
                                string pair = text.Substring(i, 2);
                                if (stats.TryGetValue(pair, out var entry))
                                    stats[pair] = (entry.Count + 1, entry.FirstIndex);
                                else
                                    stats[pair] = (1, i);
                            }
                        }

                        if (stats.Count >= n)
                        {
                            List<(string Pair, int Count, int FirstIndex)> pairs = new List<(string, int, int)>(stats.Count);
                            foreach (var kv in stats)
                                pairs.Add((kv.Key, kv.Value.Count, kv.Value.FirstIndex));

                            pairs.Sort((a, b) =>
                            {
                                int cmp = b.Count.CompareTo(a.Count);
                                return cmp != 0 ? cmp : a.FirstIndex.CompareTo(b.FirstIndex);
                            });

                            (string, char)[] tempTable = new (string, char)[n];
                            string compressed = text;

                            for (int i = 0; i < n; i++)
                            {
                                string pair = pairs[i].Pair;
                                char code = codes[i];
                                tempTable[i] = (pair, code);
                                compressed = compressed.Replace(pair, code.ToString());
                            }

                            table = tempTable;
                            answer = compressed;
                        }
                    }
                }
            }
            // end

            return answer;
        }

        public int[,] Task4(string text)
        {
            int[,] answer = null;

            // code here
            if (text != null)
            {
                string[] words = GetWords(text);
                if (words == null || words.Length == 0)
                {
                    answer = new int[0, 2];
                }
                else
                {
                    Dictionary<int, int> syllableCounts = new Dictionary<int, int>();
                    int maxSyllables = 0;

                    for (int i = 0; i < words.Length; i++)
                    {
                        int syllables = CountSyllables(words[i]);
                        if (syllables > maxSyllables)
                            maxSyllables = syllables;

                        if (syllableCounts.ContainsKey(syllables))
                            syllableCounts[syllables]++;
                        else
                            syllableCounts[syllables] = 1;
                    }

                    int[,] result = new int[maxSyllables, 2];
                    for (int s = 1; s <= maxSyllables; s++)
                    {
                        result[s - 1, 0] = s;
                        result[s - 1, 1] = syllableCounts.ContainsKey(s) ? syllableCounts[s] : 0;
                    }

                    answer = result;
                }
            }
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;

            // code here
            if (symbols != null && words != null && symbols.Length == words.Length)
            {
                string[] reconstructed = new string[symbols.Length];
                int totalAdded = 0;
                bool valid = true;

                for (int i = 0; i < symbols.Length; i++)
                {
                    if (symbols[i] == null)
                    {
                        valid = false;
                        break;
                    }

                    reconstructed[i] = ReconstructArticle(symbols[i]);
                    totalAdded += UpdateArticleWords(reconstructed[i], ref words[i]);
                }

                if (valid)
                {
                    texts = reconstructed;
                    answer = totalAdded;
                }
            }
            // end

            return answer;
        }
    }
}
