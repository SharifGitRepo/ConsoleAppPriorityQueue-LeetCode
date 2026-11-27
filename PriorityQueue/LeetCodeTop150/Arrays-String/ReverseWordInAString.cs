using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    internal class ReverseWordInAString
    {
        /*Given a input string s, reverse the order of the words.
         * A word is defined as a sequence of non space characters. The words in s will be separated by at least one space.
         * 
         * Return a string of words in reverse order concatenated by a single space.
         * 
         * Note: that s may contain a leading and trailing spaces, or multile spaces between two words. The returned string should only have 
         * a single space separating the words. Do not include any extra space.
         * 
         * Example 1:

            Input: s = "the sky is blue"
            Output: "blue is sky the"
          Example 2:

            Input: s = "  hello world  "
            Output: "world hello"
            Explanation: Your reversed string should not contain leading or trailing spaces.
          Example 3:

            Input: s = "a good   example"
            Output: "example good a"
            Explanation: You need to reduce multiple spaces between two words to a single space in the reversed string.
         * 
         */

        public string ReverseWords(string s)
        {
            //string str = "the sky is blue";
            //string[] strsplit = str.Split(' ');
            int i = s.Length - 1;
            StringBuilder result = new StringBuilder();

            while (i >= 0)
            {
                //skip spaces
                while (i >= 0 && s[i] == ' ')
                    i--;
                if (i < 0)
                    break;
                //Find the end of word
                int end = i;

                //Move to start of the word
                while (i >= 0 && s[i] != ' ')
                    i--;

                int start = i + 1;
                //Append word
                if (result.Length > 0)
                {
                    result.Append(' ');
                }
                result.Append(s.Substring(start, end - start + 1));
            }
           
            return result.ToString();
        }
        public static void Main(string[] args)
        {
            ReverseWordInAString reverseWordInAString = new ReverseWordInAString();
            reverseWordInAString.ReverseWords("a");
        }
    }
}
