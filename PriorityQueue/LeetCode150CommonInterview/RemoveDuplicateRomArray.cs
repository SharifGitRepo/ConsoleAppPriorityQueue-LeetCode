using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class RemoveDuplicateRomArray
    {
        public static int[] RemoveDuplicateFromArray(int[] nums)
        {
            if(nums == null)
                return new int[0];

            var seen = new HashSet<int>();
            var result = new List<int>();

            foreach(var item in nums)
            {
                if(seen.Add(item))
                {
                    result.Add(item);
                }
            }
            return result.ToArray();
        }

        public static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 2, 4, 1, 5 };
            RemoveDuplicateFromArray(nums);
        }
    }
}
