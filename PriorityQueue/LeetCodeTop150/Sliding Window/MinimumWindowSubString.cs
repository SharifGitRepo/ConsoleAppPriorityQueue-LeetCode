using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Sliding_Window
{
    /*Minimum Word Substring
     * 
     * Given two strings s and t of length m and n respectively, return the minimum window substring of s such that every character in t (including duplicates) 
     * is included in the window.   If there is no such substring, return the empty string "".
     * 
     * The testcases will be generated such that the answer is unique.
     * 
     * Example 1:

        Input: s = "ADOBECODEBANC", t = "ABC"
        Output: "BANC"
        Explanation: The minimum window substring "BANC" includes 'A', 'B', and 'C' from string t.

      Example 2:

        Input: s = "a", t = "a"
        Output: "a"
        Explanation: The entire string s is the minimum window.
     * 
     * 
     * Example 3:

        Input: s = "a", t = "aa"
        Output: ""
        Explanation: Both 'a's from t must be included in the window.
        Since the largest window of s only has one 'a', return empty string.

     */
    internal class MinimumWindowSubString
    {
        public string MinimumWindow(string s, string t)
        {
            Dictionary<char, int> need = new Dictionary<char, int>();
            foreach(char c in t)
            {
                if (!need.ContainsKey(c))
                    need[c] = 0;
                need[c]++;
            }

            Dictionary<char, int> window = new Dictionary<char, int>();
            int required = need.Count;
            int formed = 0;

            int left = 0, right = 0;
            int minLen = int.MaxValue;
            int start = 0;

            while (right < s.Length)
            {
                char c = s[right];

                if (!window.ContainsKey(c))
                    window[c] = 0;
                window[c]++;

                if (need.ContainsKey(c) && window[c] == need[c])
                    formed++;

                //Shrinking window
                while(left <= right && formed == required)
                {
                    if(right - left + 1 < minLen)
                    {
                        minLen = right - left + 1;
                        start = left;
                    }

                    char leftChar = s[left];
                    window[leftChar]--;

                    if (need.ContainsKey(leftChar) && window[leftChar] < need[leftChar])
                        formed--;

                    left++;
                }
                right++;
            }
            return minLen == int.MaxValue ? "" : s.Substring(start, minLen);
        }
        public static void Main(string[] args)
        {
            string s = "ADOBECODEBANC", t = "ABC";
            MinimumWindowSubString minimumWordSubString = new MinimumWindowSubString();
            minimumWordSubString.MinimumWindow(s, t);
        }
    }
}
