using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Stacks
{
    /*Design a stack that supports push, pop, top, and retrieving the minimum element in constant time.

        Implement the MinStack class:

            MinStack() initializes the stack object.
            void push(int val) pushes the element val onto the stack.
            void pop() removes the element on the top of the stack.
            int top() gets the top element of the stack.
            int getMin() retrieves the minimum element in the stack.
            You must implement a solution with O(1) time complexity for each function.
     * 
     * Example 1:

            Input
                ["MinStack","push","push","push","getMin","pop","top","getMin"]
                [[],[-2],[0],[-3],[],[],[],[]]

            Output
                [null,null,null,null,-3,null,0,-2]

            Explanation
                MinStack minStack = new MinStack();
                minStack.push(-2);
                minStack.push(0);
                minStack.push(-3);
                minStack.getMin(); // return -3
                minStack.pop();
                minStack.top();    // return 0
                minStack.getMin(); // return -2
     * 
     */
    internal class MinStack
    {
        public class Min_Stack
        {
            private Stack<int> stack;
            private Stack<int> minStack;

            public Min_Stack()
            {
                stack = new Stack<int>();
                minStack = new Stack<int>();
            }

            public void Push(int val)
            {
                stack.Push(val);

                //Push min value so far
                if (minStack.Count == 0)
                    minStack.Push(val);
                else
                    minStack.Push(Math.Min(val, minStack.Peek()));
            }

            public void Pop()
            {
                stack.Pop();
                minStack.Pop();
            }

            public int Top()
            {
               return stack.Peek();
            }

            public int GetMin()
            {
                return minStack.Peek();
            }
        }
        public static void Main(string[] args)
        {
            Min_Stack minstack = new Min_Stack();  
            minstack.Push(-2);
            minstack.Push(0);
            minstack.Push(-3);
            minstack.GetMin();
            minstack.Pop();
            minstack.Pop();
            minstack.GetMin();
        }
    }
}
