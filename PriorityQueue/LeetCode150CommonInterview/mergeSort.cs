using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class mergeSort
    {
        public static void MergeSort(int[] array)
        {
            if (array == null || array.Length <= 1)
                return;

            MergeSortHelper(array, 0, array.Length - 1);


        }
        public static void MergeSortHelper(int[] array, int left, int right)
        {
            if (left < right)
            {
                int mid = left + (right - left) / 2;
                MergeSortHelper(array, left, mid);
                MergeSortHelper(array, mid + 1, right);
                Merge(array, left, mid, right);
            }
        }
        private static void Merge(int[] array, int left, int mid, int right)
        {
            int n1 = mid - left + 1;
            int n2 = right - mid;

            int[] leftArray = new int[n1];
            int[] rightArray = new int[n2];

            Array.Copy(array, left, leftArray, 0, n1);
            Array.Copy(array, mid + 1, rightArray, 0, n2);

            int i = 0, j = 0, k = left;
            while (i < n1 && j < n2)
            {
                if (leftArray[i] <= rightArray[j])
                {
                    array[k++] = leftArray[i++];
                }
                else
                {
                    array[k++] = rightArray[j++];
                }
            }

            while (i < n1)
            {
                array[k++] = leftArray[i++];
            }

            while (j < n2)
            {
                array[k++] = rightArray[j++];
            }
        }
        public static void Main(string[] args)
        {
            int[] nums = { 5, 2, 9, 1, 5, 6 };
            MergeSort(nums);
        }
    }
}
