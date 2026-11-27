using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class MinimumSubArraySum_Revers_KadanesAlgo
    {
        public static int MinSubArraySum(int[] nums)
        {
            int currentMin = nums[0];
            int minSum = nums[0];

            for (int i = 1; i < nums.Length; i++)
            {
                currentMin = Math.Min(nums[i], currentMin + nums[i]);
                minSum = Math.Min(minSum, currentMin);
            }

            return minSum;
        }

        public static void Main(string[] args)
        {
            //int[] nums = { -2, 1, -3, 4, -1, 2, 1 };
            int[] nums = { 1, 2, 3, 4, 5, 6 };
            MinSubArraySum(nums);
        }
    }
}
