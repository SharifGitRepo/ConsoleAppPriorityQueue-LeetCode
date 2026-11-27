using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class MaximumSubarraySum
    {
        public static int MaxSubArraySum(int[] nums)
        {
            int currentSum = nums[0];
            int maxSum = nums[0];

            for(int i=1;i<nums.Length;i++)
            {
                currentSum = Math.Max(nums[i], currentSum + nums[i]);
                maxSum = Math.Max(maxSum, currentSum);
            }
            return maxSum;
        }

        public static void Main(string[] args)
        {
            //int[] nums = { -2, 1, -3, 4, -1, 2, 1 };
            int[] nums = { 1, 2, 3, 4, 5, 6 };
            MaxSubArraySum(nums);
        }
    }
}

/*
 * All Possible Subarrays
Starting from index 0
[-2]
[-2, 1]
[-2, 1, -3]
[-2, 1, -3, 4]
[-2, 1, -3, 4, -1]
[-2, 1, -3, 4, -1, 2]
[-2, 1, -3, 4, -1, 2, 1]
Starting from index 1
[1]
[1, -3]
[1, -3, 4]
[1, -3, 4, -1]
[1, -3, 4, -1, 2]
[1, -3, 4, -1, 2, 1]
Starting from index 2
[-3]
[-3, 4]
[-3, 4, -1]
[-3, 4, -1, 2]
[-3, 4, -1, 2, 1]
Starting from index 3
[4]
[4, -1]
[4, -1, 2]
[4, -1, 2, 1]   ✅ (Maximum sum = 6)
 */