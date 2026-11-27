using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Stacks
{/*Valid PArenthesis
  * 
  * Given a string just containing characters '(', ')', '{', '}', '[' and ']' determine if the input string is valid?
  * 
  * An input string is valid if
  * 
  * 1. Open brackets must be closed by the same type of brackets.
  * 2. Open brackets must be closed in the same order.
  * 3. Every closed bracket has a correcposing open bracket of the same type.
  * 
  * Example 1:

        Input: s = "()"

        Output: true

    Example 2:

        Input: s = "()[]{}"

        Output: true

    Example 3:

        Input: s = "(]"

        Output: false

    Example 4:

        Input: s = "([])"

        Output: true

    Example 5:

        Input: s = "([)]"

        Output: false
  * 
  * 
  * 
  */
    internal class ValidParenthesis
    {
        public bool IsValid(string s)
        {
            Stack<char> stack = new Stack<char>();
            
            foreach( char c in s)
            {
                if (c == '(' || c == '{' || c == '[')
                {
                    stack.Push(c);
                }
                else
                {
                    if (stack.Count == 0)
                        return false;

                    char top = stack.Pop();
                    if(c == ')' && top != '('
                     || c == '}' && top != '{'
                     || c == ']' && top != '[')
                    {
                        return false;
                    }
                }
            }
            return stack.Count ==0;
        }
        public static void Main(string[] args)
        {
            ValidParenthesis validParenthesis = new ValidParenthesis();
            string s = "([)]";
            validParenthesis.IsValid(s);
        }
    }
}
