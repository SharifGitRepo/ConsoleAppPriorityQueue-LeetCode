using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    /*
     80. Remove duplicate from sorted array 2
    Given an integer array nums sorted in non-decreasing order, remove some duplicate in-place such that each unique element appears at most twice.
    The relative order of the elements should bekept the same.

    Since it is impossible to change the length of the array in some languages, you must instead have the result be placed in the first part of the array
    nums. More formally, if there are k elements after removing the duplicates, then the first k elements of nums should hold the final result. It does not
    matter what you leave beyond the first k elements.

    Return k after placing the final result in the first k slots of nums.
    Do not allocate extra space for another array. You must do this by modifying the input array in-place with O(1) extra memory.

    Example 1:

    Input: nums = [1,1,1,2,2,3]
    Output: 5, nums = [1,1,2,2,3,_]
    Explanation: Your function should return k = 5, with the first five elements of nums being 1, 1, 2, 2 and 3 respectively.
    It does not matter what you leave beyond the returned k (hence they are underscores).
     */
    internal class RemoveDupFromSortArray2
    {
        static int RemoveDuplicate(int[] nums)
        {
            int k = 0;
            foreach(int num in nums)
            {
                if(k<2 || num != nums[k-2])
                {
                    nums[k]=num;
                    k++;
                }
            }
            return k;
        }
        public static void Main(string[] args)
        {
            int[] nums = { 1, 1, 1, 2, 2, 3 };
            RemoveDuplicate(nums);
        }
    }
}
