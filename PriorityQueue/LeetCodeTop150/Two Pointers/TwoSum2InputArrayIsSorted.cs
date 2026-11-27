using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Two_Pointers
{
    /*Two sum II Input Array is sorted
     * Given a 1-indexed array of integers numbers that is already sorted in non-decreasing order, find two numbers such that they add up
     * to a specific target number. Let these two numbers be numbers[index1] and numbers[index2] where 1 <= index1 <= index2 <= numbers.Length
     * 
     * Return the indices of the two numbers, index1 and index2 added by one as an integer array [index1, index2] of length 2.
     * 
     * the tests are generated such that there is exactly one solution. You may not use the same element twice.
     * 
     * Your solution must use only constant extra space.
     * 
     * Example 1:

        Input: numbers = [2,7,11,15], target = 9
        Output: [1,2]
        Explanation: The sum of 2 and 7 is 9. Therefore, index1 = 1, index2 = 2. We return [1, 2].

       Example 2:

        Input: numbers = [2,3,4], target = 6
        Output: [1,3]
        Explanation: The sum of 2 and 4 is 6. Therefore index1 = 1, index2 = 3. We return [1, 3].
       Example 3:

        Input: numbers = [-1,0], target = -1
        Output: [1,2]
        Explanation: The sum of -1 and 0 is -1. Therefore index1 = 1, index2 = 2. We return [1, 2].

     */
    internal class TwoSum2InputArrayIsSorted
    {
        public int[] SumArray(int[] array, int target)
        {
            int left = 0;
            int right = array.Length - 1;

            while (left < right)
            {
                int sum = array[left] + array[right];

                if(sum == target)
                {
                    //+1 because the array is 1 indexed
                    return new int[] { left + 1, right + 1 };
                }
                if(sum < target)
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }
            //Problem guarantees exactly one solution
            return new int[0];
        }

        public static void Main(string[] args)
        {
            TwoSum2InputArrayIsSorted twoSum2InputArrayIsSorted = new TwoSum2InputArrayIsSorted();
            int[] array = { 2, 7, 11, 15 };
            int target = 9;
            twoSum2InputArrayIsSorted.SumArray(array, target);
        }
    }
}
