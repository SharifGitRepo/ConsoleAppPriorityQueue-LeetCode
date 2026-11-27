using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class SortArrayWithMinHeap
    {
        public static int SortArray(int[] nums, int k)
        {
            var minHeap = new PriorityQueue<int, int>();
            HashSet<int> set = new HashSet<int>();

            foreach (int num in nums)
            {
                if (!set.Contains(num))
                {
                    set.Add(num);
                    minHeap.Enqueue(num, num);

                    if (minHeap.Count > k)
                        minHeap.Dequeue();
                }
            }

            if (minHeap.Count < k)
                throw new ArgumentException("Not enough elements");

            return minHeap.Peek();
        }
        public static void Main(string[] args)
        {
            //When finding the 2nd highest
            int[] arr = { 2, 3, 1, 2, 4, 3 };
            SortArray(arr, 2);
        }
    }
}
