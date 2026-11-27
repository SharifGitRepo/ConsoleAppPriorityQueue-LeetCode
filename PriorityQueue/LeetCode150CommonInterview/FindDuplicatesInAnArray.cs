using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class FindDuplicatesInAnArray
    {
        public static void FindDuplicates(int[] nums)
        {
            HashSet<int> set = new HashSet<int>();
            HashSet<int> duplicates = new HashSet<int>();

            foreach(int num in nums)
            {
                if(!set.Add(num))
                {
                    duplicates.Add(num);
                }
            }
            foreach(int num in duplicates)
            {
                Console.WriteLine(num);
            }
            Console.ReadLine();
        }

        public static void Main(string[] args)
        {
            int[] nums = { 1, 2, 3, 4, 2, 5, 6, 3, 7 };
            FindDuplicates(nums);
        }
    }
}
