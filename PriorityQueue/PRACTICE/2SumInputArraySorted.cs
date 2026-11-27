using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    
    internal class _2SumInputArraySorted
    {
        public int[] TwoSumInputArraySorted(int[] nums, int target)
        {
            int left = 0;
            int right = nums.Length - 1;
            while(left<right)
            {
                int sums = nums[left] + nums[right];
                if (target == sums)
                {
                    return new int[] { left + 1, right + 1 };
                }
                if(sums< target)
                {
                    left++;
                }
                else
                {
                    right--;
                }
            }
            return new int[0];
        }
        public static void Main(string[] args)
        {
            int[] nums = { 2, 7, 11, 15 };
            int target = 9;
            _2SumInputArraySorted   sumInputArraySorted = new _2SumInputArraySorted();
            sumInputArraySorted.TwoSumInputArraySorted(nums, target);
        }
    }
}
