using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Two_Pointer
{
    internal class MaxSubArray
    {
        public static int MaxSubArray1(int[] nums)
        {
            int maxSum = nums[0], curr = nums[0];
            for (int i = 1; i < nums.Length; i++)
            {
                curr = Math.Max(nums[i], curr + nums[i]);
                maxSum = Math.Max(maxSum, curr);
            }
            return maxSum;
        }
        public static void Main(string[] args)
        {
            //Kadanes's algorithma
            //Find the contiguous subarray with the largest sum.
            int[] nums = { 4, -1, 2, 1 };
            MaxSubArray1(nums);
        }
    }
}
