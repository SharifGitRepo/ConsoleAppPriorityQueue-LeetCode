using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.Backtracking
{
    internal class LetterCombinationOfPhoneNumber
    {
        Dictionary<string, string> map = new Dictionary<string, string>();

        public IList<string> LetterCombinations(string digits)
        {
            var result = new List<string>();
            if(string.IsNullOrEmpty(digits))
                return result;

            map.Add("2", "abc");
            map.Add("3", "def");
            map.Add("4", "ghi");
            map.Add("5", "jkl");
            map.Add("6", "mno");
            map.Add("7", "pqrs");
            map.Add("8", "tuv");
            map.Add("9", "wxyz");

            BackTrack(digits, 0, "", result);
            return result; 
        }

        public void  BackTrack(string digits, int index,string current, List<string> result)
        {
            if(index == digits.Length)
            {
                result.Add(current);
                return;
            }

            //Get the letters from current digit
            string letters = map[digits[index].ToString()];

            //try each letter 
            foreach(char c in letters)
            {
                BackTrack(digits, index + 1, current + c, result);
            }
        }
        public static void Main(string[] args)
        {
            LetterCombinationOfPhoneNumber obj= new LetterCombinationOfPhoneNumber();
            var result =  obj.LetterCombinations("3");
        }
    }
}
