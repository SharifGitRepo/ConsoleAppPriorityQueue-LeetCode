using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    /*Find the index of first occurence in a string
     * 
     * Given two string needle and haystack, return the index of first occurence of needle in the haystack. or -1 if needle is not part of the
     * haystack.
     * 
     * Example 1:

        Input: haystack = "sadbutsad", needle = "sad"
        Output: 0
        Explanation: "sad" occurs at index 0 and 6.
        The first occurrence is at index 0, so we return 0.

       Example 2:

        Input: haystack = "leetcode", needle = "leeto"
        Output: -1
        Explanation: "leeto" did not occur in "leetcode", so we return -1.
     * 
     */
    internal class IndexOfFirstOccuranceInAString
    {
        public int StrStr(string haystack, string needle)
        {
            if(needle.Length == 0) 
                return 0;
            if (needle.Length > haystack.Length)
                return -1;

            for(int i=0;i <= haystack.Length - needle.Length; i++)
            {
                int j = 0;
                while(j < needle.Length && haystack[i + j] == needle[j])
                {
                    j++;
                }
                if (j == needle.Length)
                    return i;
            }
            return -1;
        }

        public static void Main(string[] args)
        {
            string haystack = "leetcode", needle = "leeto";
            IndexOfFirstOccuranceInAString indexOfFirstOccuranceInAString = new IndexOfFirstOccuranceInAString();
            indexOfFirstOccuranceInAString.StrStr(haystack, needle);
        }
    }
}
