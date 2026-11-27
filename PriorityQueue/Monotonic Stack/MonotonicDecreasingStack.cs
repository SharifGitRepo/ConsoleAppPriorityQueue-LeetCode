using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Monotonic_Stack
{
    class MonotonicDecreasingStack
    {
        public static void Main(string[] args)
        {
            Stack<int> stack = new Stack<int>();
            //stack.Push(1);
            //stack.Push(2);
            //stack.Push(3);

            //stack.Pop();
            int[] nums = { 3, 1, 4, 1, 5, 9, 2, 6 };
            //for (int i = 0; i < nums.Length; i++)
            //{
            //    stack.Push(nums[i]);
            //    if (stack.Count == 2 && nums.Length != i+1)
            //    {
            //        while (stack.Peek() < nums[i + 1])
            //        {
            //            stack.Pop();
            //            if (stack.Count == 0)
            //            {
            //                break;
            //            }
            //        }
            //    }
            //}
            foreach(var num in nums)
            {
                while(stack.Count>0 && stack.Peek() < num) 
                {
                    stack.Pop();
                }
                stack.Push(num);
            }
            List<int> restlt = new List<int>(stack);
            restlt.Reverse();
            foreach (var item in restlt)
            {
                Console.WriteLine(item.ToString());
            }
            Console.ReadLine();
        }
    }
}
