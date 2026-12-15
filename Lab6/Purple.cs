using System;
using System.Security.Cryptography.X509Certificates;

namespace Lab6
{
    public class Purple
    {
        #region  place for your methods (4+)
        public string Reverse(string t, int a, int b)
        {
            string xd = "";
            foreach (char c in t[a..b]) xd = xd + c;
            return t[..a] + xd + t[b..];
        }
        public string Reverse(string t)
        {
            string xd = "";
            foreach (char c in t) xd = xd + c;
            return xd;
        }
        public string AddSpaces()

        #endregion
        
        public string Task1(string text)
        {
            string answer = null;
            
            // code here

            
            // end

            return answer;
        }
        public string[] Task2(string text, int lineSize)
        {
            string[] answer = null;
            
            // code here

            
            // end

            return answer;
        }
        public string Task3(string text, int n, out (string, char)[] table)
        {
            string answer = null;
            table = null;

            // code here


            // end

            return answer;
        } 
        public int[,] Task4(string text)
        {
            int[,] answer = null;
            
            // code here

            
            // end

            return answer;
        }

        public int Task5(char[][] symbols, ref string[][] words, out string[] texts)
        {
            int answer = 0;
            texts = null;
            
            // code here

            
            // end
            
            return answer;
        }
    }
}