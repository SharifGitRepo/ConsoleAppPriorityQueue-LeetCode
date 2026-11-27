using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.HashMap
{
    /*Word Pattern
     * Given a pattern and a string s, find if s follows the same pattern.
     * 
     * Here follow means a full match, such that there is a bijection between a letter in pattern and a non-empty word i s. Specifically
     * 
     * Each letter in pattern maps to exactly one unique word in s.
     * Each unique word in s maps to exactly one letter in pattern.
     * No two letters maps to the same word, and no two words map to the same letter.
     * 
     * 
     * Example 1:

            Input: pattern = "abba", s = "dog cat cat dog"

            Output: true

            Explanation:

                The bijection can be established as:

                'a' maps to "dog".
                'b' maps to "cat".


    Example 2:

          Input: pattern = "abba", s = "dog cat cat fish"

          Output: false

    Example 3:

         Input: pattern = "aaaa", s = "dog cat cat dog"

         Output: false
     * 
     * 
     * 
     */
    internal class WordPattern
    {
        public bool WordPatt(string pattern, string s)
        {
            string[] words = s.Split(' ');
            if (pattern.Length != words.Length)
                return false;

            Dictionary<char, string> charToWord = new Dictionary<char, string>();
            Dictionary<string, char> wordToChar = new Dictionary<string, char>();

            for(int i=0;i< pattern.Length;i++)
            {
                char c = pattern[i];
                string word = words[i];

                //char --> word mapping
                if (charToWord.ContainsKey(c))
                {
                    if (charToWord[c] != word)
                        return false;
                }
                else
                {
                    charToWord[c] = word;
                }

                // word --> char mapping
                if(wordToChar.ContainsKey(word))
                {
                    if (wordToChar[word] != c)
                        return false;
                }
                else
                {
                    wordToChar[word] = c;
                }
            }
            return true;
        }
        public static void Main(string[] args)
        {
            WordPattern wordPattern = new WordPattern();
            wordPattern.WordPatt("abba", "dog cat cat dog");
        }
    }
}
