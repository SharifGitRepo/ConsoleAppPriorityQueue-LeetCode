using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class BinarySearch
    {
        public static bool Binary_Search(int[] nums, int k)
        {
            if (nums == null)
                return false;

            int left = 0;
            int right = nums.Length-1;
            while (left <= right) //Search as long as there is at least one element left to check
            {
                int mid = left + (right - left) / 2; //Prevents overflow
                if (nums[mid] == k)
                    return true;

                if (k < nums[mid])
                {
                    right = mid - 1;
                }
                else
                {
                    left = mid + 1;
                }
            }
            return false;
        }

        public static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 5, 6, 7 };
            int k = 3;
            Binary_Search(nums,k);
        }
    }
}
