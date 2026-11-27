using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.HashMap
{
    internal class ValidAnagram
    {
        /* Valid Anagram
         * 
         * Given two strings s and t, return true if t is an anagram of s, and false otehrwise.
         * 
         * Example 1:

                Input: s = "anagram", t = "nagaram"

                Output: true

           Example 2:

                Input: s = "rat", t = "car"

                Output: false
         * 
         */
        public bool IsAnagram(string s, string t)
        {
            if (s.Length != t.Length)
                return false;       

            int[] count = new int[26];

            foreach (char c in s)
                count[c - 'a']++;

            foreach(char c  in t)
            {
                count[c - 'a']--;
                if (count[c -'a'] < 0)
                    return false;
            }
            return true;
        }
        public static void Main(string[] args)
        {
            ValidAnagram validAnagram = new ValidAnagram();
            validAnagram.IsAnagram("anagram", "nagarao");
        }
    }
}
