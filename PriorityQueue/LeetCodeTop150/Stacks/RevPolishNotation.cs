using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Stacks
{
    /*Evaluate Reverse Polish Notation
     * You are given an array of strings tokens that represents an arithmatic expression in Reverse Polish Notation.
     * Evaluate the expression. Return an integer that represents the value of the expression.
     * 
     * Note:
     * The valid operators are '+', '-', '*' and '/'
     * Each operand may be in integer or another expression.
     * The division between two integers alwaays truncates towards zero.
     * There will not be any division by zero.
     * The input represents a valid arithmatic expression in Reverse Polish Notation.
     * The answer and all the intermediate calculations can be represented in a 32-bit integer.
     * 
     * Example 1:

            Input: tokens = ["2","1","+","3","*"]
            Output: 9
            Explanation: ((2 + 1) * 3) = 9

      Example 2:

            Input: tokens = ["4","13","5","/","+"]
            Output: 6
            Explanation: (4 + (13 / 5)) = 6

     Example 3:

            Input: tokens = ["10","6","9","3","+","-11","*","/","*","17","+","5","+"]
            Output: 22
            Explanation: ((10 * (6 / ((9 + 3) * -11))) + 17) + 5
            = ((10 * (6 / (12 * -11))) + 17) + 5
            = ((10 * (6 / -132)) + 17) + 5
            = ((10 * 0) + 17) + 5
            = (0 + 17) + 5
            = 17 + 5
            = 22
     * 
     */
    internal class RevPolishNotation
    {
    }
}
