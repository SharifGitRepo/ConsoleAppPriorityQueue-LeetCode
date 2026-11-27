using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class IsPAlindrome
    {
        public bool IsPalin(string s)
        {
            //string s = "madam";
            //char[] str = s.ToCharArray();
            int left = 0;
            int right = str.Length-1;

            while (left < right) //you are at the same character (middle element) no need to compare it with itself.
            {
                if (s[left] != s[right])
                    return false;

                left++;
                right--;
            }
            return true;
        }
        public static void Main(string[] args)
        {
            string s = "madam";
            IsPAlindrome isPAlindrome = new IsPAlindrome();
            isPAlindrome.IsPalin(s);
        }
    }
}
