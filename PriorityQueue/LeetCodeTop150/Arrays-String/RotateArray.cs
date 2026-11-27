using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    /* 189. Rotate Array 
     * Given an integer array nums, rotate the array to the right by k steps, where k is non-negative.
     * Example 1:

      Input: nums = [1,2,3,4,5,6,7], k = 3
      Output: [5,6,7,1,2,3,4]
      Explanation:
      rotate 1 steps to the right: [7,1,2,3,4,5,6]
      rotate 2 steps to the right: [6,7,1,2,3,4,5]
      rotate 3 steps to the right: [5,6,7,1,2,3,4]

      Example 2:

      Input: nums = [-1,-100,3,99], k = 2
      Output: [3,99,-1,-100]
      Explanation: 
      rotate 1 steps to the right: [99,-1,-100,3]
      rotate 2 steps to the right: [3,99,-1,-100]
     */
    internal class RotateArray
    {
        static void RotateTheArray(int[] nums, int k)
        {
            int length = nums.Length;
            k = k % length; //handle case where k is greater than length

            Reverse(nums, 0, length - 1); //Reverse the whole array
            Reverse(nums, 0, k - 1); //Reverse the first k elements
            Reverse(nums, k, length - 1); //Reverse the remaining elements
        }
        private static void Reverse(int[] nums, int left, int right)
        {
            while(left<right)
            {
                int temp = nums[left];
                nums[left] = nums[right];
                nums[right]=temp;
                left++;
                right--;
            }
        }
        public static void Main(string[] args)
        {
            int[] nums = { 1,2,3,4,5,6,7 };
            int k = 3;
            RotateTheArray(nums, k);
        }
    }
}
