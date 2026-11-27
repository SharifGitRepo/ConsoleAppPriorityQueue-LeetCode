using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.Backtracking
{
    internal class CombinationSum_1
    {
        public static IList<IList<int>> CombinationSum(int[] candidates, int target)
        {
            var result = new List<IList<int>>();
            Array.Sort(candidates); // sort for early pruning
            Backtrack(candidates, target, 0, new List<int>(), result);
            return result;
        }

        private static void Backtrack(int[] candidates, int remaining, int start,
               List<int> path, IList<IList<int>> result)
        {
            if (remaining == 0)
            {
                result.Add(new List<int>(path)); // found valid combination
                return;
            }

            for (int i = start; i < candidates.Length; i++)
            {
                if (candidates[i] > remaining) break; // pruning — sorted array

                path.Add(candidates[i]);                          // CHOOSE
                Backtrack(candidates, remaining - candidates[i],  // EXPLORE (reuse i)
                          i, path, result);
                path.RemoveAt(path.Count - 1);                   // UNDO
            }
        }

        public static void Main(string[] args)
        {
            int[] candidates = { 2, 3, 6, 7 };
            int target = 7;
            CombinationSum(candidates, target);
        }
    }
}
