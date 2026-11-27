using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class QuickSort
    {
        public static void QuickSort1(int[] array)
        {
            if (array == null || array.Length <= 1)
                return;

            QuickSortHelper(array, 0, array.Length - 1);
        }

        private static void QuickSortHelper(int[] array, int low, int high)
        {
            if (low < high)
            {
                int pivotIndex = Partition(array, low, high);
                QuickSortHelper(array, low, pivotIndex - 1);
                QuickSortHelper(array, pivotIndex + 1, high);
            }
        }
        private static int Partition(int[] array, int low, int high)
        {
            int pivot = array[high];
            int i = low - 1;

            for (int j = low; j < high; j++)
            {
                if (array[j] <= pivot)
                {
                    i++;
                    (array[i], array[j]) = (array[j], array[i]);
                }
            }
            (array[i + 1], array[high]) = (array[high], array[i + 1]);
            return i + 1;
        }

        public static void Main(string[] args)
        {
            int[] nums = { 5, 2, 9, 1, 5, 6 };
            QuickSort1(nums);
            Console.WriteLine(string.Join(", ", nums));
        }
    }
}
