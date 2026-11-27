using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Two_Pointer
{
    internal class TwoPointer
    {
        public static int[] TwoSum(int[] nums, int target)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();
            for (int i = 0; i < nums.Length; i++)
            {
                int complement = target - nums[i];
                if (map.ContainsKey(complement))
                {
                    return new int[] { map[complement], i };
                }
                map[nums[i]] = i;
            }
            return new int[] { -1, -1 };
        }
        public static void Main(string[] args)
        {
            //Given an array of integers nums and an integer target, return indices of the two numbers such that they add up to target.
            int[] nums = { 1, 2, 3, 5, 7, 8 };
            int target = 12;
            TwoSum(nums, target);
        }
    }
}
