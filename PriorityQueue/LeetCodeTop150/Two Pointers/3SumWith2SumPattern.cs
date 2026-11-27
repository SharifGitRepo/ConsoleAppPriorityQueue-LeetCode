using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Two_Pointers
{
    internal class _3SumWith2SumPattern
    {
        public static IList<IList<int>> ThreeSum(int[] nums, int k)
        {
            List<IList<int>> result = new List<IList<int>>();

            for (int i = 0; i < nums.Length - 2; i++)
            {
                HashSet<int> set = new HashSet<int>();

                for (int j = i + 1; j < nums.Length; j++)
                {
                    int complement = k - nums[i] - nums[j];

                    if (set.Contains(complement))
                    {
                        result.Add(new List<int> { nums[i], nums[j], complement });
                    }

                    set.Add(nums[j]);
                }
            }

            return result;
        }
        public static void Main(string[] args)
        {
            int[] nums = { 1,2,-1,0,-2,1};
            int k = 0;
            ThreeSum(nums, k);
        }
    }
}
