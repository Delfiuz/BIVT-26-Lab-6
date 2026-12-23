using System;

namespace Lab6
{
    public class White
    {
        #region  place for your methods (2+)


        #endregion

        public double Task1(string text)
        {
            static int GetWordsCount(string text)
            {
                char[] punctuations = new char[] { '.', '!', '?', ',', ':', '\'', ';', '–', '(', ')', '[', ']', '{', '}', '/' };
                int k = 0;
                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i] == ' ')
                    {
                        k++;
                    }
                    char temp = text[i];
                    int Flag = 0;
                    for (int l = 0; l < punctuations.Length; l++)
                    {
                        if (temp == punctuations[l])
                        {
                            Flag = 1;
                        }
                    }
                    k += Flag;
                }
                return k;
            }
            static int GetSentenses(string text)
            {
                int k = 0;
                for (int i = 0; i < text.Length; i++)
                {
                    if (text[i] == '?')
                    {
                        k++;
                    }
                    if (text[i] == '!')
                    {
                        k++;
                    }
                    if (text[i] == '.')
                    {
                        k++;
                    }
                }
                return k;
            }
            int answer = GetWordsCount(text) / GetSentenses(text);
            return answer;
        }
        public int Task2(string text, int vowels)
        {
            static string[] GetWords(string text)
            {
                char[] punctuations = new char[] { '.', '!', '?', ',', ':', '\'', ';', '–', '(', ')', '[', ']', '{', '}', '/' };
                string[] words = text.Split(punctuations, StringSplitOptions.RemoveEmptyEntries);
                return words;
            }
            int answer = 0;
            string[] words = GetWords(text);
            char[] vowelss = new char[] {'Ё','У','Е','А','О','Э','Я','И','Ю','ё','у','е','а','о','э','я','и','ю','e','y','u','i','o','a','E','Y','U','I','O','A'};
            foreach (string a in words)
            {
                int k = 0;
                foreach (char b in a)
                {
                    for (int j = 0; j < vowelss.Length; j++)
                    {
                        if (b == vowelss[j])
                        {
                            k++;
                        }
                    }
                }
                if (k == vowels)
                {
                    answer++;
                }
            }
            return answer;
        }
        public string Task3(string text, string[,] table)
        {
            string answer = null;

            return answer;
        }
        public int Task4(string text)
        {
            int ConvertCharToInt (char a)
            {
                if (a == '0')
                {
                    return 0;
                }
                if (a == '1')
                {
                    return 1;
                }
                if (a == '2')
                {
                    return 2;
                }
                if (a == '3')
                {
                    return 3;
                }
                if (a == '4')
                {
                    return 4;
                }
                if (a == '5')
                {
                    return 5;
                }
                if (a == '6')
                {
                    return 6;
                }
                if (a == '7')
                {
                    return 7;
                }
                if (a == '8')
                {
                    return 8;
                }
                if (a == '9')
                {
                    return 9;
                }
                return 999;
            }
            int answer = 0;
            foreach (char i in text)
            {
                if (i == '1' || i == '2' || i == '3' || i == '4' || i == '5' || i == '6' || i == '7' || i == '8' || i == '9' || i == '0')
                {
                    answer+= ConvertCharToInt(i);
                }
            }
            return answer;
        }
        public int Task5(char[][] symbols, out char[][] letters)
        {
            int answer = 0;
            int count = 0;
            int lengths = new int[symbols.GetLength(0)];
            foreach (char[] a in symbols)
            {
                for (int i = 0; i < a.Length; i++)
                {
                    for (int j = 0; j < a.Length - i-1; j++)
                    {
                        if (a[j] > a[j + 1])
                        {
                            char temp = a[j];
                            a[j] = a[j + 1];
                            a[j + 1] = temp;
                        }
                    }
                }
                int k = 1;
                for (int i = 1; i < a.Length; i++)
                {
                    if (a[i] != a[i - 1])
                    {
                        k++;
                    }
                }
                if (answer < k)
                {
                    answer = k;
                }
                char[] lettertwo = new char[k];
                lettertwo[0] = a[0];
                int ik = 1;
                for (int i = 1; i < a.Length; i++)
                {
                    if (a[i] != a[i - 1])
                    {
                        lettertwo[ik] = a[i];
                        ik++;
                    }
                }
                lengths[count] = lettertwo.Length;
                count++;
            }
            for (int i = 0; i < count; i++)
            {
                new char[][]; letters[i] = new char[lengths[i]];
            }
            count = 0;
            foreach (char a in symbols)
            {
                int ikk = 1;
                letters[count][0] = a[0];
                for (int i = 1; i < a.Length; i++)
                {
                    if (a[i] != a[i - 1])
                    {
                        letters[count][ikk] = a[i];
                        ikk++;
                    }
                }
                count++;
            }
            return answer;
        }
    }
}
