using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class MaxWindiwSum
    {
        public static int MaximumWindowSum(int[] nums, int k)
        {
            int windowSum = 0;
            for (int i = 0; i < k; i++)
                windowSum = windowSum + nums[i];

            int maxSum = windowSum;

            for (int i = k; i < nums.Length; i++)
            {
                windowSum = windowSum - nums[i - k] + nums[i];
                maxSum = Math.Min(maxSum, windowSum);
            }
            return maxSum;
        }

        public static void Main(string[] args)
        {
            int[] arr = { 2, 3, 1, 2, 4, 3 };
            MaximumWindowSum(arr, 3);
        }
    }
}
