using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.AccessControl;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Sliding_Window
{
    /* Longest substring without repeating character
     * 
     * Given a string s, find the length of the longest substring without duplicate character.
     * 
     * Example 1:

            Input: s = "abcabcbb"
            Output: 3
            Explanation: The answer is "abc", with the length of 3. Note that "bca" and "cab" are also correct answers.

       Example 2:

            Input: s = "bbbbb"
            Output: 1
            Explanation: The answer is "b", with the length of 1.

       Example 3:

            Input: s = "pwwkew"
            Output: 3
            Explanation: The answer is "wke", with the length of 3.
            Notice that the answer must be a substring, "pwke" is a subsequence and not a substring.
     * 
     * 
     */
    internal class LongestSubStringWithoutRepeatingCharacter
    {
        public int LengthOfLongestSubstring(string s)
        {
            HashSet<char> set = new HashSet<char>();
            int left = 0;
            int maxLength = 0;

            for(int right =0; right < s.Length; right++)
            {
                //If duplicate then shrink the window
                while (set.Contains(s[right]))
                {
                    set.Remove(s[left]);
                    left++;
                }

                set.Add(s[right]);
                maxLength = Math.Max(maxLength, right - left + 1);
            }
            return maxLength;
        }
        public static void Main(string[] args)
        {
            string s = "pwwkew";
            LongestSubStringWithoutRepeatingCharacter longestSubStringWithoutRepeatingCharacter = new LongestSubStringWithoutRepeatingCharacter();
            longestSubStringWithoutRepeatingCharacter.LengthOfLongestSubstring(s);
        }
    }
}
