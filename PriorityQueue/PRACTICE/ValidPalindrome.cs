using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class ValidPalindrome
    {
        public bool IsPalindrome(string s)
        {
            int left = 0;
            int right = s.Length - 1;

            while(left < right)
            {
                while (left < right && !char.IsLetterOrDigit(s[left]))
                    left++;
                while (left < right && !char.IsLetterOrDigit(s[right]))
                    right--;

                if (char.ToLower(s[left]) !=  char.ToLower(s[right]))
                {
                    return false;
                }

                left++;
                right--;
            }
            return true;
        }
        public static void Main(string[] args)
        {
            string s = "A man, a plan, a canal: Panama";
            ValidPalindrome validPalindrome = new ValidPalindrome();
            validPalindrome.IsPalindrome(s);
        }
    }
}
