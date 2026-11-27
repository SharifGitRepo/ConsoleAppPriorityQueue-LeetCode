using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Sliding_Window
{
    internal class MaximumSizeSubArraySum
    {
        public static int MaximumSizeSubArrayLength(int[] nums, int k)
        {
            int left = 0;
            int sum = 0;
            int maxSum = int.MinValue;
            for (int right = 0; right < nums.Length; right++)
            {
                sum = sum + nums[right];
                while (sum >= k)
                {
                    maxSum = Math.Max(maxSum, right - left + 1);
                    sum = sum - nums[left];
                    left++;
                }
            }
            return maxSum == int.MinValue ? 0 : maxSum;
        }

        public static void Main(string[] args)
        {
            int[] arr = { 2, 3, 1, 2, 4, 3 };
            MaximumSizeSubArrayLength(arr, 7);
        }
    }
}
