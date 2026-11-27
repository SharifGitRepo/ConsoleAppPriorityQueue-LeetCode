using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue
{
    class Find_K_Pairs_with_Smallest_Sums
    {
        public static void Main(string[] args)
        {
            //int[] nums1 = [1, 7, 11], nums2 = [2, 4, 6];
            int[] nums1 = { 7, 2, 4 }, nums2 = { 1, 2, 4 };
            int k = 3;
            var res =  KSmallestPairs(nums1, nums2, k);
        }

        public static IList<IList<int>> KSmallestPairs(int[] nums1, int[] nums2, int k)
        {
            PriorityQueue<int, int> priorityQueue = new PriorityQueue<int, int>(Comparer<int>.Create((a,b)=>(a-b)));
            List<PriorityQueue<int, int>> resList = new List<PriorityQueue<int, int>>();
            IList<IList<int>> resList1= new List<IList<int>>();
            List<int> res= new List<int>();
            for (int i = 0; i < nums1.Length; i++)
            {
                for(int j = 0; j < nums2.Length; j++)
                {
                    priorityQueue.Enqueue(nums2[j], nums1[i]);
                }
            }
            for(int i = 0; i < k; i++)
            {
                //var item = priorityQueue.
                //res.Add(item);
                //resList1.Add(new List<int> { 1,2});
                priorityQueue.TryDequeue(out int a, out int b);
                resList1.Add(new List<int> { a, b });
            }
            return resList1;
        }
    }

}
