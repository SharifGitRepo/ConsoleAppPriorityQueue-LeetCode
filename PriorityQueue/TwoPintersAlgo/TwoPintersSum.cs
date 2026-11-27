using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace PriorityQueue.TwoPintersAlgo
{
    class TwoPintersSum
    {
        public static void Main(string[] args)
        {
            int[] a = { -8, 1, 4,6, 10, 45 };
            int Target = 16;

           bool res = TwoSum(a, Target);
        }

        static bool TwoSum(int[] arr, int Target)
        {
            Array.Sort(arr);
            bool res = false;
            int l=0, r = arr.Length - 1;
            int sum =0;
            //for(int i = 0; i < arr.Length; i++)
            //{
            //    sum = arr[l] + arr[r];
            //    if (sum < Target)
            //    {
            //        l++;
            //        sum = arr[l] + arr[r];
            //    }
            //    else
            //    {
            //        r--;
            //        sum = arr[l] + arr[r];
            //    }
            //    if (sum == Target)
            //    {
            //        res = true;
            //        break;
            //    }
            //}
            while (l < r)
            {
                sum = arr[l] + arr[r];
                if (sum == Target)
                {
                    res = true;
                    break; 
                }
                if (sum > Target)
                {
                    r--;
                }
                else
                {
                    l++;
                }
            }
            return res;
        }
    }
}
