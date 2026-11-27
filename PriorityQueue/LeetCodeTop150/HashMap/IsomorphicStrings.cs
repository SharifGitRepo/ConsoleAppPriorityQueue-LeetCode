using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.HashMap
{
    /*Isomorphic String
     * Given two srings s and t, determine if they are isomorphic.
     * 
     * Two strings s and t are isomorphic if the characters in s can be replaced to get t.
     * 
     * All occurrences of a character must be replaced with another character while preserving the order of characters. 
     * No two characters may map to the same character, but a character may map to itself.
     * 
     * 
     * Example 1:

            Input: s = "egg", t = "add"

            Output: true

            Explanation:

            The strings s and t can be made identical by:

            Mapping 'e' to 'a'.
            Mapping 'g' to 'd'.
     Example 2:

            Input: s = "foo", t = "bar"

            Output: false

            Explanation:

            The strings s and t can not be made identical as 'o' needs to be mapped to both 'a' and 'r'.

    Example 3:

            Input: s = "paper", t = "title"

            Output: true
     * 
     * 
     */
    internal class IsomorphicStrings
    {
        public bool IsIsomorphic(string s, string t)
        {
            if (s.Length != t.Length)
                return false;
            Dictionary<char, char> sToT = new Dictionary<char, char>();
            Dictionary<char, char> tToS = new Dictionary<char, char>();

            for(int i=0;i< s.Length;i++)
            {
                char c1 = s[i];
                char c2 = t[i];

                //s -> t mapping
                if(sToT.ContainsKey(c1))
                {
                    if (sToT[c1] != c2)
                        return false;
                }
                else
                {
                    sToT[c1] = c2;
                }
                //t --> s mapping
                if(tToS.ContainsKey(c2))
                {
                    if (tToS[c2] != c1)
                        return false;
                }
                else
                {
                    tToS[c2] = c1;
                }
            }
            return true;
        }
        public static void Main(string[] args)
        {
            IsomorphicStrings isomorphicStrings = new IsomorphicStrings();
            isomorphicStrings.IsIsomorphic("egg", "add");
        }
    }
}
