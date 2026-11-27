using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class PreixSum_1
    {

        public static int CountSumInArray(int[] array, int k)
        {
            int sum = 0, count = 0;
            Dictionary<int, int> dict = new Dictionary<int, int>();
            dict[0] = 1;
            for(int i=0;i< array.Length; i++)
            {
                sum = sum + array[i];
                if (dict.ContainsKey(sum-k))
                {
                    count = count + dict[sum - k];
                }
                dict[sum] = 0;
                dict[sum]++;
            }
            return count;
        }
        public static void Main(string[] args)
        {
            //int[] nums = { 1, 2, 3 };
            int[] nums = { 1, -1, 5, -2, 3 };
            int k = 3;
            int result = CountSumInArray(nums, k);
        } 
    }
}
