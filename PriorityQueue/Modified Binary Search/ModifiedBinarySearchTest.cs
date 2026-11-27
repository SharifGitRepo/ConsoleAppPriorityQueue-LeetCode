using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Modified_Binary_Search
{
    class ModifiedBinarySearchTest
    {
        public static void Main(string[] args)
        {
            //int[] nums = { 1, 4, 5, 8, 11, 15, 21, 45, 70, 100 };
            //int[] A = { 3, 4, 5, 6, 7, 0, 1, 2 };
            int[] A = { 6, 7, 0, 1, 2, 3, 4, 5 };
            int st = 0;
            int end = A.Length - 1;
            int ele = 0;

            while (st<=end)
            {
                int mid = st + (end - st) / 2;
                if(ele == A[mid])
                {
                    Console.WriteLine(  "Index is at {0}", mid);
                    break;
                }
                if (A[st] <= A[mid])
                {
                    //high = mid - 1;
                    if(ele >= A[st]  && ele <= A[mid])
                    {
                        end = mid - 1;
                    }
                    else
                    {
                        st = mid + 1;
                    }
                }
                else
                {
                    if (ele >= A[mid] && ele <= A[end])
                    {
                        st = mid + 1;
                    }
                    else
                    {
                        end = mid - 1;
                    }
                }
            }
        }
    }
}
