using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Sliding_Wndow
{
    internal class LongestSubStringWithoutRepeatingCharacter
    {
        //Input: s = "abcabcbb"
        //Output: 3
        //Explanation: The answer is "abc", with the length of 3.
        public int LengthOfLongestSubstring(string s)
        {
            Dictionary<char, int> map = new Dictionary<char, int>();    
            int left =0,right=0,max_len=0;
            for( right = 0; right < s.Length; right++)
            {
                while (map.ContainsKey(s[right]))
                {
                    map.Remove(s[left]);
                    left = left+1;
                }
                map.Add(s[right], right);
            }
            return Math.Max(map.Count, left);
        }
        public static void Main(string[] args)
        {
            //string s = "abcabcbb";
            string s = "pwwkew";
            LongestSubStringWithoutRepeatingCharacter obj = new LongestSubStringWithoutRepeatingCharacter();
            int result = obj.LengthOfLongestSubstring(s);
        }
    }
}
