using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    /*
     26. Remove Duplicates from Sorted Array
     Given an integer array nums sorted in non-decreasing order, remove the duplicates in-place such that each unique element appears only once. 
    The relative order of the elements should be kept the same.

    Consider the number of unique elements in nums to be k​​​​​​​​​​​​​​. After removing duplicates, return the number of unique elements k.

    The first k elements of nums should contain the unique numbers in sorted order. The remaining elements beyond index k - 1 can be ignored.
      
    Example 1:

    Input: nums = [1,1,2]
    Output: 2, nums = [1,2,_]
    Explanation: Your function should return k = 2, with the first two elements of nums being 1 and 2 respectively.
    It does not matter what you leave beyond the returned k (hence they are underscores).
     */
    internal class RemoveDuplicateFromSortedArray
    {
        static int RemoveDupFromSortArray(int[] nums)
        {
            if (nums.Length == 0)
                return 0;

            int k = 1;
            int[] result = new int[nums.Length] ;
            for(int i=1;i<nums.Length;i++)
            {
                if (nums[i] != nums[i-1])
                {
                    nums[k] = nums[i];
                    k++;
                }
            }
            return k;
        }

        public static void Main(string[] args)
        {
            int[] nums = { 1, 1, 2 };
            RemoveDupFromSortArray(nums);
        }
    }
}
