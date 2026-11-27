using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Sliding_Window
{
    /*Substring with Concatanation of All Words
     * You are giving a string s and an array of strings words. All the strings of words are of the same length. 
     * 
     * A concatenated string is a string that exactly contains all the strings of any permutation of words concatenated.
     * 
     * For example, if words = ["ab","cd","ef"], then "abcdef", "abefcd", "cdabef", "cdefab", "efabcd", and "efcdab" are all concatenated 
     * strings. "acdbef" is not a concatenated string because it is not the concatenation of any permutation of words.
       Return an array of the starting indices of all the concatenated substrings in s. You can return the answer in any order.


    

      Example 2:

            Input: s = "wordgoodgoodgoodbestword", words = ["word","good","best","word"]

            Output: []

            Explanation:

            There is no concatenated substring.

      Example 3:

            Input: s = "barfoofoobarthefoobarman", words = ["bar","foo","the"]

            Output: [6,9,12]

            Explanation:

            The substring starting at 6 is "foobarthe". It is the concatenation of ["foo","bar","the"].
            The substring starting at 9 is "barthefoo". It is the concatenation of ["bar","the","foo"].
            The substring starting at 12 is "thefoobar". It is the concatenation of ["the","foo","bar"].

     * Example 1:

            Input: s = "barfoothefoobarman", words = ["foo","bar"]

            Output: [0,9]

            Explanation:

                The substring starting at 0 is "barfoo". It is the concatenation of ["bar","foo"] which is a permutation of words.
                The substring starting at 9 is "foobar". It is the concatenation of ["foo","bar"] which is a permutation of words.
     * 
     * 
     */
    internal class StringWithConcatanationOfAllWords
    {
        public IList<int> FindSubstring(string s, string[] words)
        {
            List<int> result = new List<int>();
            if (s.Length == 0 || words.Length == 0)
                return result;

            int wordLen = words[0].Length;
            int wordCount = words.Length;
            int totalLength = wordLen * wordCount;

            //frequency of map words
            Dictionary<string, int> wordMap = new Dictionary<string, int>();
            foreach(var word in words)
            {
                if (!wordMap.ContainsKey(word))
                    wordMap[word] = 0;
                wordMap[word]++;
            }
            //Try each offset
            for(int i=0;i< wordLen;i++)
            {
                int left = i;
                int count = 0;
                Dictionary<string, int> windowMap = new Dictionary<string, int>();
                for(int right =i; right + wordLen <= s.Length; right += wordLen)
                {
                    string word = s.Substring(right, wordLen);
                    if (wordMap.ContainsKey(word))
                    {
                        if (!windowMap.ContainsKey(word))
                            windowMap[word] = 0;
                        windowMap[word]++;
                        count++;

                        //Too manu occurances shrink the window.
                        while (windowMap[word] > wordMap[word])
                        {
                            string leftWord = s.Substring(left, wordLen);
                            windowMap[leftWord]--;
                            left += wordLen;
                            count--;
                        }
                        //valid window
                        if (count == wordCount)
                        {
                            result.Add(left);
                        }
                    }
                    else
                    {
                        //reset window
                        windowMap.Clear();
                        count = 0;
                        left = right + wordLen;
                    }
                }
            }
            
            return result;
        }
        public static void Main(string[] args)
        {
            string s = "barfoothefoobarman";
            string[] words = { "foo", "bar" };
            StringWithConcatanationOfAllWords stringWithConcatanationOfAllWords = new StringWithConcatanationOfAllWords();
            stringWithConcatanationOfAllWords.FindSubstring(s, words);
        }
    }
}
