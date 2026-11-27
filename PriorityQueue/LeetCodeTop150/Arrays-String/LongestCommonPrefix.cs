using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    /*Write a function to find the longest common prefix string amongst an array of strings
     * If there is no common prefix return an empty string "".
     * 
     * Example 1:

            Input: strs = ["flower","flow","flight"]
            Output: "fl"
      Example 2:

            Input: strs = ["dog","racecar","car"]
            Output: ""
        Explanation: There is no common prefix among the input strings.
     * 
     */
    internal class LongestCommonPrefix
    {
        public string LongCommPrefix(string[] strs)
        {
            if (strs == null || strs.Length == 0)
                return "";

            for (int i = 0; i < strs[0].Length; i++)
            {
                char currentChar = strs[0][i];

                for (int j = 1; j < strs.Length; j++)
                {
                    // If index exceeds current string length or mismatch occurs
                    if (i >= strs[j].Length || strs[j][i] != currentChar)
                    {
                        return strs[0].Substring(0, i);
                    }
                }
            }

            return strs[0];
        }
        public static void Main(string[] args)
        {
            LongestCommonPrefix longestCommonPrefix = new LongestCommonPrefix();
            string[] s = { "flower", "flow" ,"flight" };

            longestCommonPrefix.LongCommPrefix(s);
        }
    }
}
