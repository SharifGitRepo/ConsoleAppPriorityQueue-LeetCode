using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    #region problem statement
    /*Roman numbers are seperated by seven different symbols I, V, X, L, C , D and M.
     * Symbol   Value
     *  I     -  1
     *  V     -  5
     *  X     -  10
     *  L     -  50
     *  C     -  100
     *  D     -  500
     *  M     -  1000
     *  
     *  For example 2 is written as II in Roman numeral, just 2 ones added together, 12 is written as XII, which is simply
     *  x + II, number 27 written as XXVII, which is XX + V +II
     *  
     *  Roman numerals are usually written from largest to smallest from left to right. However numerals for four is not IIII.
     *  Instead the number 4 is written as IV. Because the one is before five we substract it making four. The same principle 
     *  applies to number nine which is written as IX. There are six instannces where substraction is used.
     *  
     *  I can be placed before V (5) and X (10) to make 4 and 9. 
     *  X can be placed before L (50) and C (100) to make 40 and 90.
     *  C can be placed before D (500) and M (1000) to make 400 and 900.
     *  
     *  Given a numeral, convert it to integer
     *  
     *  Example 1:

            Input: s = "III"
            Output: 3
            Explanation: III = 3.

        Example 2:

            Input: s = "LVIII"
            Output: 58
            Explanation: L = 50, V= 5, III = 3.

        Example 3:

            Input: s = "MCMXCIV"
            Output: 1994
            Explanation: M = 1000, CM = 900, XC = 90 and IV = 4.
     */
    #endregion
    internal class RomanToInteger
    {
        public int RomanToInt(string s)
        {
            Dictionary<char, int> dict = new Dictionary<char, int>
            {
                {'I', 1 },
                {'V', 5 },
                {'X', 10 },
                {'L', 50 },
                {'C', 100 },
                {'D', 500 },
                {'M', 1000 }
            };

            int total = 0;
            for(int i=0; i<s.Length;i++)
            {
                if (i+1 < s.Length && dict[s[i]] < dict[s[i + 1]]) 
                {
                    total = total - dict[s[i]];
                } 
                else
                {
                    total = total + dict[s[i]];
                }
            }
            return total;
        }
        public static void Main(string[] args)
        {
            RomanToInteger romanToInteger = new RomanToInteger();
            romanToInteger.RomanToInt("MCMXCIV");
        }
    }
}
