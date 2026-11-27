using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue
{
    //Find sum between index 3 and 6
    class PrefixSumBetweenTwoIndexOfArray
    {
        public static void Main(string[] args)
        {
            int[] a = { 4, 5, 8, 7, 3, 2, 1, 9 };
            int r = 6;
            int l = 3;
            int[] PrefixSum = new int[r+1];

            PrefixSum[0] = a[0];
            for(int i = 1; i <= 6; i++)
            {
                PrefixSum[i] = PrefixSum[i - 1] + a[i];
            }
            int res = PrefixSum[r] - PrefixSum[l-1];
        }
    }
}
