using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    internal class RemoveElementFromArray
    {
        static int RemoveElement(int[] nums, int val)
        {
            int k = 0;
            for(int i=0;i< nums.Length;i++)
            {
                if (nums[i] != val)
                {
                    nums[k] = nums[i];
                    k++;
                }
            }
            return k;
        }
        public static void Main(string[] args)
        {
            int[] nums = { 3, 2, 2, 3 };
            int val = 3;
            RemoveElement(nums, val);
        }
    }
}
