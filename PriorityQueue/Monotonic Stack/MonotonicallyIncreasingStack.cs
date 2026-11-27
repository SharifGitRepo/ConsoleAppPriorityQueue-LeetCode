using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue
{
    class MonotonicallyIncreasingStack
    {
        public static void Main(string[] args)
        {
            int[] nums = { 3, 1, 4, 1, 5, 9, 2, 6 };
            Stack<int> stack = new Stack<int>();
            //for(int i=0;i< nums.Length; i++)
            //{
            //    stack.Push(nums[i]);
            //    if(i < nums.Length - 1)
            //    {
            //        while (stack.Peek() > nums[i + 1])
            //        {
            //            stack.Pop();
            //        }
            //    }

            //}
            //foreach(var item in stack)
            //{
            //    Console.WriteLine(item);
            //    Console.ReadLine();
            //}

            foreach(int num in nums)
            {
                // While stack is not empty AND top of stack is more than the current element
                while(stack.Count> 0 && stack.Peek() > num)
                {
                    stack.Pop();
                }
                stack.Push(num);
            }
            List<int> result = new List<int>(stack);
            result.Reverse();
            foreach(var item in result)
            {
                Console.WriteLine(item);
            }
            Console.ReadLine();
        }
    }
}
