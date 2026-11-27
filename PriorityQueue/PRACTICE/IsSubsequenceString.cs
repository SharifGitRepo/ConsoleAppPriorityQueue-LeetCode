using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class IsSubsequenceString
    {
        public bool IsSubsequence(string s, string t)
        {
            int i = 0, j = 0;
            while(i< s.Length && j< t.Length)
            {
                if (s[i] == t[j])
                    

                i++;

                j++;

            }
            return i == s.Length;
        }

        public static void Main(string[] args)
        {
            string s = "abc";
            string t = "ahbgdc";

            IsSubsequenceString isSubsequenceString = new IsSubsequenceString();
            isSubsequenceString.IsSubsequence(s, t);
        }
    }
}
