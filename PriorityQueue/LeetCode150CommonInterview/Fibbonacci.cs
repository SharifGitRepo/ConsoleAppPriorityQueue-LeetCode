using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class Fibbonacci
    {
        public static long Fibonacci(int n)
        {
            if (n <= 1)
                return 0;

            long previous = 0;
            long current = 1;
            for (int i = 2; i <= n; i++)
            {
                long next = previous + current;
                previous = current;
                current = next;
            }
            return current;
        }

        public static void Main(string[] args)
        {
            //  Fibbonacci numbers
            Fibonacci(8);
        }
    }
}
