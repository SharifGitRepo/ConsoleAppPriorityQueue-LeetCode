using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue
{
    class PriorityQueue_Min_Heap
    {
        public static void Main(string[] args)
        {
            int k = 3; //here k is the number of largest or smallest elements.
            int[] nums = { 5, 7, 2, 3, 77, 23 };

            PriorityQueue<int, int> priorityQueue = new PriorityQueue<int, int>(Comparer<int>.Create((a, b) => b - a));
            for (int i = 0; i < nums.Length; i++)
            {
                priorityQueue.Enqueue(nums[i], nums[i]);
            }
            int[] a = new int[k];
            for (int i = 0; i < k; i++)
            {
                a[i]=priorityQueue.Dequeue();
                Console.WriteLine(a[i]);
            }
            Console.ReadKey();
        }
    }
}
