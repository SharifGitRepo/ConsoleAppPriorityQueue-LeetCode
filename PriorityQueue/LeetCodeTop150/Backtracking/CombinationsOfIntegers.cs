using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/* Given two integers n and k, return all possible combinations of k numbers chosen from the range [1, n].

You may return the answer in any order.

Example 1:

Input: n = 4, k = 2
Output: [[1,2],[1,3],[1,4],[2,3],[2,4],[3,4]]
Explanation: There are 4 choose 2 = 6 total combinations.
Note that combinations are unordered, i.e., [1,2] and [2,1] are considered to be the same combination.
Example 2:

Input: n = 1, k = 1
Output: [[1]]
Explanation: There is 1 choose 1 = 1 total combination.
 * 
 * 
 * 
 */

namespace PriorityQueue.LeetCodeTop150.Backtracking
{
    internal class CombinationsOfIntegers
    {
        public static IList<IList<int>> Combine(int n, int k)
        {
            var result = new List<IList<int>>();
            Backtrack(1, n, k, new List<int>(), result);
            return result;
        }

        private static void  Backtrack(int start, int n, int k, List<int> current, List<IList<int>> result)
        {
            //Base case combination complete
            if (current.Count == k)
            {
                result.Add(new List<int>(current));
                return;
            }

            //Pruning: last valid start = n - (k - current.Count) + 1
            int end = n - (k - current.Count) + 1;
            for(int i = start; i <= end;i++)
            {
                current.Add(i); //choose
                Backtrack(i+1, n, k, current, result); //
                current.RemoveAt(current.Count - 1); //undo
            }
        }

        public static void Main(string[] args)
        {
            int n = 4, k = 2;
            Combine(n, k);
        }
        
    }
}
