using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class MinWindowSum
    {
        public static int MinimumWindowSum(int[] nums, int k)
        {
            int windowSum = 0;
            for (int i = 0; i < k; i++)
                windowSum = windowSum + nums[i];

            int minSum = windowSum;
            for(int i=k;i<nums.Length;i++)
            {
                windowSum = windowSum - nums[i - k] + nums[i];
                minSum = Math.Min(minSum, windowSum);
            }
            return minSum;
        }
        public static void Main(string[] args)
        {
            int[] arr = { 2, 3, 1, 2, 4, 3 };
            MinimumWindowSum(arr, 3);
        }
    }
}

