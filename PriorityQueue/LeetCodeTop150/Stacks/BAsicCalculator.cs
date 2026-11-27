using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Stacks
{
    /* Given a string s representing a valid expression, implement a basic calculator to evaluate it, and return the result of the evaluation.

       Note: You are not allowed to use any built-in function which evaluates strings as mathematical expressions, such as eval().

 

        Example 1:

            Input: s = "1 + 1"
            Output: 2
        Example 2:

            Input: s = " 2-1 + 2 "
            Output: 3
        Example 3:

            Input: s = "(1+(4+5+2)-3)+(6+8)"
            Output: 23
     * 
     */
    internal class BAsicCalculator
    {
        public int Calculator(string s)
        {
            int result = 0;
            int number = 0;
            int sign = 1; // 1 if for + and -1 is for -
            Stack<int> stack = new Stack<int>();

            foreach (char c in s)
            {
                if (char.IsDigit(c))
                {
                    number = number * 10 + (c - '0'); //(c - '0'), It converts a character digit (like '5') into its integer value (5).
                }
                else if(c == '+')
                {
                    result += sign * number;
                    number = 0;
                    sign = 1;
                }
                else if(c == '-')
                {
                    result += sign * number;
                    number = 0;
                    sign = -1;
                }
                else if(c == '(')
                {
                    stack.Push(result);
                    stack.Push(sign);
                    result = 0;
                    sign = 1;
                }
                else if(c == ')')
                {
                    result += sign * number;
                    number = 0;
                    result *= stack.Pop();
                    result += stack.Pop();
                }
            }
            return result + sign * number; 
        }

        public static void Main(string[] args)
        {
            BAsicCalculator basicCalculator = new BAsicCalculator();
            basicCalculator.Calculator("2-1 + 2");
        }
    }
}
