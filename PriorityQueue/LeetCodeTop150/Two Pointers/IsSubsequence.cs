using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Two_Pointers
{
    /*Is Subsequence
     * 
     * Given two strings s and t, return true is s is a subsequence of t, or false otherwise.
     * 
     * A subsequenec of a string is a new string that is formed from the original string by dleting some(can be none) of the characters
     *  without disturbing the relative positions of the remaining chanracters(i.e ace is a subsequence of "abcde" while "aec" is not.) )
     * 
     * Example 1:

            Input: s = "abc", t = "ahbgdc"
            Output: true
       Example 2:

            Input: s = "axc", t = "ahbgdc"
            Output: false
     */
    internal class IsSubsequence
    {
        bool IsSubseq(string s, string t)
        {
            int i=0,j = 0;
            
            while(i < s.Length && j < t.Length)
            {
                if (s[i] == t[j])
                    i++;

                j++;
            }
           
            return i == s.Length;
        }

        public static void Main(string[] args)
        {
            IsSubsequence isSubsequence = new IsSubsequence();
            isSubsequence.IsSubseq("abc", "ahbgdc");
        }
    }
}
