using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class ValidAnagram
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
            string s = "anagram"; string t = "nagaram";
            ValidAnagram validAnagram = new ValidAnagram();
            validAnagram.IsAnagram(s, t);
        }
    }
}
