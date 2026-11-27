using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class ReverseAnArryInt
    {
        public int[] RevArray(int[] nums)
        {

            int left = 0;
            int right = nums.Length - 1;
            while (left < right)
            {
                int temp = nums[left];
                nums[left] = nums[right];
                nums[right] = temp;
                left++;
                right--;
            }
            return nums;
        }
        public static void Main(string[] args)
        {
            int[] nums = { 2, 7, 8, 0 };
            ReverseAnArryInt r = new ReverseAnArryInt();
            r.RevArray(nums);
        }
    }
}
