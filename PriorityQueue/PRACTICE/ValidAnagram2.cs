using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class ValidAnagram2
    {
        public bool IsAnagram(string s, string t)
        {
            if (s.Length != t.Length)
                return false;

            int[] count = new int[26];
            foreach(char c in s)
            {
                count[c - 'a']++;
            }
            foreach(char c in t)
            {
                count[c - 'a']--;
                if (count[c - 'a'] < 0)
                    return false;
            }
            return true;
        }
        public static void Main(string[] args)
        {
            string s = "anagram";
            string t = "nagaram";
            ValidAnagram2 valid = new ValidAnagram2();
            valid.IsAnagram(s, t);
        }
    }
}
