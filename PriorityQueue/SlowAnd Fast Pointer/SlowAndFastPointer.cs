using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.SlowAnd_Fast_Pointer
{
    //Q.Find the middle element of a given array?
    class SlowAndFastPointer
    {
        public static void Main(string[] args)
        {
            //fast pointer take 2 jumps
            //int[] arr = { 6, 7, 8, 9, 2 };
            //int[] arr = { 45, 2, 3, 4, 78, 9, 0, -12 };
            int[] arr = { 45, 2, 3, 4, 78, 9, 0, -12,21 };
            int slow_pt = 0;
            int fast_pt = 0;
            for(int i = 0; i < arr.Length; i++)
            {
                if (fast_pt < arr.Length - 1)
                {
                    fast_pt = fast_pt + 2;
                    slow_pt = slow_pt + 1;
                }
                else
                {
                    break;
                }
            }
            int res = arr[slow_pt];
        }
    }
}
