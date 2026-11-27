using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Two_Pointers
{
    internal class TwoSumUseMapArrayUnsorted
    {
        /*
         * 
         */
        public int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();

            for(int i=0; i < nums.Length; i++)
            {
                int complement = target - nums[i];
                if(map.ContainsKey(complement))
                {
                    return new int[] { map[complement], i };
                }

                if (!map.ContainsKey(nums[i]))
                {
                    map[nums[i]] = i;
                }
            }
            return new int[0];
        }
        public static void Main(string[] args)
        {
            TwoSumUseMapArrayUnsorted twoSumUseMapArrayUnsorted = new TwoSumUseMapArrayUnsorted();
            int[] nums = { 2, 11, 7, 15 };
            twoSumUseMapArrayUnsorted.TwoSum(nums, 9);
        }
    }
}
