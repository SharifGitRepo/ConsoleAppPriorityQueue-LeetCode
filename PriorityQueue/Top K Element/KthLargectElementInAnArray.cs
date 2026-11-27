using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue
{
    class KthLargectElementInAnArray
    {
        public static void Main(string[] args)
        {
            int[] a = { 4, 10, 3, 15, 1 };
            int k = 3;

            PriorityQueue<int, int> minHeap = new PriorityQueue<int, int>();
            for (int i = 0; i < k; i++)
            {
                minHeap.Enqueue(a[i], a[i]);
            }

            for(int i = k;  i < a.Length; i++)
            {
                minHeap.Dequeue();
            }


            //int[] heapArr = Hepify(a);
            //heapSort(heapArr);
            List<int> sortedList = new List<int>();
            List<int> sortedList1 = new List<int>();
            Hepify(a, sortedList, sortedList1);
        }
        static void Hepify(int[] a , List<int> sortedList, List<int> sortedList1 )
        {
            ////List<int> sortedList = new List<int>();
            ////List<int> sortedList1 = new List<int>();
            for (int i = 0; i < a.Length; i++)
            {
                int n = a.Length;
                int l = 2 * i + 1;
                int r = 2 * i + 2;

                if (l < n && a[i] < a[l])
                {
                    int temp = a[i];
                    a[i] = a[l];
                    a[l] = temp;
                }
                if (r < n && a[i] < a[r])
                {
                    int temp = a[i];
                    a[i] = a[r];
                    a[r] = temp;
                }
                sortedList.Add(a[i]);
            }
            sortedList1.Add(sortedList.FirstOrDefault());
            sortedList.RemoveAt(0);
            Hepify(sortedList.ToArray(), sortedList, sortedList1);
        }
        //static void heapSort(int[] a)
        //{
        //    List<int> sortedList = new List<int>();
        //    List<int> heapArray = new List<int>();
        //    sortedList.Add(a[0]);
            
        //    for(int i = 0;i< a.Length;i++)
        //    {
        //        heapArray.Add(a[i]);
        //    }
        //    heapArray.RemoveAt(0);

        //    Hepify(heapArray.ToArray(), sortedList, sortedList1);
        //}

    }
}
