using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class Swap_two_numbers_without_temp_variable
    {
        public static void Swap2NumWithoutTemp(int a, int b)
        {
            //int a1 = 10, b1 = 20;
            a = a + b;
            b = a - b;
            a = a - b;

            Console.WriteLine(  "a = "+ a + '\n' + "b = "+ b);
            Console.ReadLine();
        }

        public static void Main(string[] args)
        {
            Swap2NumWithoutTemp(10, 20);
        }
    }
}
