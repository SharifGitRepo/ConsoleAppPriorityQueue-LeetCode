using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class TwoSumSorted
    {
        public int[] TwoSumArrayNotSorted(int[] nums,int target)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();
            for(int i=0;i< nums.Length;i++)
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
            int[] nums = { 3, 2, 4 };
            TwoSumSorted twoSumSorted = new TwoSumSorted();
            twoSumSorted.TwoSumArrayNotSorted(nums, 7);
        }
    }
}
