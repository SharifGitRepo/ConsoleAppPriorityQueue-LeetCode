using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Sliding_Wndow
{
    class SlidingWindow
    {
        public static void Main(string[] args)
        {
            int[] arr = { 4, 5, 7, 2, 8, 11 };
            int w = 4;
            int c = 0;
            int max = 0;
            for (int i= 0; i < w; i++)
            {
                c = c + arr[i];
            }
            max=c;
            for(int j = 1; j < arr.Length-w+1; j++)
            {
                max = max - arr[j - 1] + arr[w + j - 1];
                max = Math.Max(c, max);
            }
            int res = max;
        }
    }
}
