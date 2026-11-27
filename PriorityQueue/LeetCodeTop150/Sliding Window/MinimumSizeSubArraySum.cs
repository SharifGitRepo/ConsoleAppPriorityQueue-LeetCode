using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Sliding_Window
{
    /*Minimum zide subarray sum
     * Given an array of positive integers nums and a positive integer target, return the minimal length of a subarray whose sum is greater than
     * or equal to target. If there is no such array return 0 instead.
     * 
     * Example 1:

        Input: target = 7, nums = [2,3,1,2,4,3]
        Output: 2
        Explanation: The subarray [4,3] has the minimal length under the problem constraint.

      Example 2:

        Input: target = 4, nums = [1,4,4]
        Output: 1

      Example 3:

        Input: target = 11, nums = [1,1,1,1,1,1,1,1]
        Output: 0
     * 
     * 
     */
    internal class MinimumSizeSubArraySum
    {
        public int MinSubArrayLen(int target, int[] nums)
        {
            int left = 0;
            int sum = 0;
            int minLength = int.MaxValue;
            
            for(int right =0; right < nums.Length; right++)
            {
                sum = sum + nums[right];
                while(sum >= target)
                {
                    minLength = Math.Min(minLength, right - left + 1);
                    sum = sum - nums[left];
                    left++;
                }
            }
            return minLength == int.MaxValue ? 0 : minLength;
        }

        public static void Main(string[] args)
        {
            MinimumSizeSubArraySum minimumSizeSubArraySum = new MinimumSizeSubArraySum();
            int[] nums = { 1, 4, 4 };
            minimumSizeSubArraySum.MinSubArrayLen(4, nums);
        }
    }
}
