using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Two_Pointers
{
    /* Valid Palindrome
     * A phrase is a palindrome if after converting all uppercase letters into lower case letters and removing all non-alphanumeric chracters 
     * it reads the same forward and backward. Alphanumeric characters include letters and numbers.
     * 
     * Given a string s, return true if it is alphanumeric, or false otherwise.
     * 
     * Example 1:

        Input: s = "A man, a plan, a canal: Panama"
        Output: true
        Explanation: "amanaplanacanalpanama" is a palindrome.
     Example 2:

        Input: s = "race a car"
        Output: false
        Explanation: "raceacar" is not a palindrome.
     Example 3:

        Input: s = " "
        Output: true
        Explanation: s is an empty string "" after removing non-alphanumeric characters.
        Since an empty string reads the same forward and backward, it is a palindrome.
     * 
     */
    internal class ValidPalindrome
    {
        public bool IsPalindrome(string s)
        {
            int left = 0;
            int right = s.Length - 1;

            while(left < right)
            {
                //Skip non-alphanumeric characters
                while (left < right && !char.IsLetterOrDigit(s[left]))
                    left++;
                while (left < right && !char.IsLetterOrDigit(s[right]))
                    right--;

                //compare characters case-insensitive
                if (char.ToLower(s[left]) != char.ToLower(s[right]))
                    return false;

                left++;
                right--;
            }
            return true;
        }

        public static void Main(string[] args)
        {
            ValidPalindrome validPalindrome = new ValidPalindrome();
            validPalindrome.IsPalindrome("A man, a plan, a canal: Panama");
        }
    }
}
