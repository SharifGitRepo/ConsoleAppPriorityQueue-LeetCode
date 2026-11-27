using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.Backtracking
{
    internal class PermutationsOfIntegers
    {
        public static IList<IList<int>> Permute(int[] nums)
        {
            var result = new List<IList<int>>();
            Backtrack(nums, new List<int>(), new bool[nums.Length], result);
            return result;
        }

        private static void Backtrack(int[] nums, List<int> path, bool[] used, List<IList<int>> result)
        {
            if(path.Count == nums.Length)
            {
                result.Add(new List<int>(path)); //snapshot and save
                return;
            }

            for(int i=0;i<nums.Length;i++)
            {
                if (used[i])
                    continue; //skip already used elements

                used[i] = true;  //choose mark as used
                path.Add(nums[i]);  //add to path
                Backtrack(nums, path, used, result); //Explore
                path.RemoveAt(path.Count - 1); //undo remove the last element
                used[i] = false;  //unmark
            }
        }
        public static void Main(string[] args)
        {
            int[] nums = {1,2,3 };
            Permute(nums);
        }
    }
}
