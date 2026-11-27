using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.HashMap
{
    /*Group Anagrams
     * Given an array of string strs, group the anagrams together. You can return the answer in any order.
     * 
     * Example 1:

            Input: strs = ["eat","tea","tan","ate","nat","bat"]

            Output: [["bat"],["nat","tan"],["ate","eat","tea"]]

            Explanation:

            There is no string in strs that can be rearranged to form "bat".
            The strings "nat" and "tan" are anagrams as they can be rearranged to form each other.
            The strings "ate", "eat", and "tea" are anagrams as they can be rearranged to form each other.

    Example 2:

            Input: strs = [""]

            Output: [[""]]

    Example 3:

            Input: strs = ["a"]

            Output: [["a"]]
     * 
     * 
     * 
     */
    internal class GroupAnagrams
    {
        public IList<IList<string >> grpAnagrams(string[] strs)
        {
            Dictionary<string,List< string>> groupMap = new Dictionary<string, List<string>>();
            foreach(string str in strs)
            {
                char[] chars = str.ToCharArray();
                Array.Sort(chars);

                string key = new string(chars);

                if (!groupMap.ContainsKey(key))
                    groupMap[key] = new List<string>();

                groupMap[key].Add(str);
            }
            return groupMap.Values.ToList<IList<string>>();
        }

        public static void Main(string[] args)
        {
            string[] strs = { "eat", "tea", "tan", "ate", "nat", "bat" };
            GroupAnagrams  groupAnagrams = new GroupAnagrams();
            groupAnagrams.grpAnagrams(strs);
        }
    }
}
