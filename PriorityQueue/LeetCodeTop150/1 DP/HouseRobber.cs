using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150._1_DP
{
    internal class HouseRobber
    {
        public static int Rob(int[] nums)
        {
            if (nums.Length == 0) return 0;
            if (nums.Length == 1) return nums[0];

            int[] dp = new int[nums.Length];
            dp[0] = nums[0];
            dp[1] = Math.Max(dp[0], nums[1]);
            for(int i =2;i<nums.Length;i++)
            {
                dp[i] = Math.Max(dp[i - 1], dp[i - 2] + nums[i]);
            }
            return dp[nums.Length-1];
        }
        public static void Main(string[] args)
        {
            int[] houses = { 1, 2, 3, 1 };
            Rob(houses);
        }
    }
}
