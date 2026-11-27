using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class GroupAnagrams
    {
        public static IList<IList<string>> Group_Anagrams(string[] strs)
        {
            Dictionary<string, List<string>> groupMap = new Dictionary<string, List<string>>();
            foreach(string str in strs)
            {
                char[] chars = str.ToCharArray();
                Array.Sort(chars);

                string key = new string(chars);

                if(!groupMap.ContainsKey(key))
                {
                    groupMap[key] = new List<string>();

                    groupMap[key].Add(str);
                }
            }
            return groupMap.Values.ToList<IList<string>>();
        }

        public static void Main(string[] args)
        {
            string[] strs = { "eat", "tea", "tan", "ate", "nat", "bat" };
            Group_Anagrams(strs);
        }
    }
}
