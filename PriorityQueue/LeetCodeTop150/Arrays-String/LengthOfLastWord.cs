using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Arrays_String
{
    /*58. Legth of last word
     * given a string s consisting of word and spaces, return the legnth of the last word in the string
     * A word is a maximal substring consisting of non-space characters only.
     * 
     * Example 1:

        Input: s = "Hello World"
        Output: 5
        Explanation: The last word is "World" with length 5.

    Example 2:

        Input: s = "   fly me   to   the moon  "
        Output: 4
        Explanation: The last word is "moon" with length 4.
    Example 3:

        Input: s = "luffy is still joyboy"
        Output: 6
        Explanation: The last word is "joyboy" with length 6.
     */
    internal class LengthOfLastWord
    {
        public int LengthOfLAstWord(string s)
        {
            int length = 0;
            int i = s.Length - 1;

            //remove tailing spaces
            while(i >= 0 && s[i] == ' ' )
            {
                i--;
            }
            //Count characters of last word
            while(i >= 0 && s[i] != ' ')
                {
                    length++;
                    i--;
                }
            return length;
        }
        public static void Main(string[] args)
        {
            LengthOfLastWord   lengthOfLastWord = new LengthOfLastWord();
            lengthOfLastWord.LengthOfLAstWord("   fly me   to   the moon  ");
        }
    }
}
