using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class BubbleSort
    {
        static void Bubble_Sort(int[] arr)
        {
            int n = arr.Length;

            for (int i = 0; i < n - 1; i++)
            {
                bool swapped = false;

                for (int j = 0; j < n - i - 1; j++)
                {
                    if (arr[j] > arr[j + 1])
                    {
                        // Swap
                        int temp = arr[j];
                        arr[j] = arr[j + 1];
                        arr[j + 1] = temp;

                        swapped = true;
                    }
                }

                // Optimization: Stop if already sorted
                if (!swapped)
                    break;
            }
        }
        static void Main()
        {
            int[] arr = { 5, 1, 4, 2, 8 };

            Bubble_Sort(arr);

            Console.WriteLine(string.Join(", ", arr));
        }
    }
}
