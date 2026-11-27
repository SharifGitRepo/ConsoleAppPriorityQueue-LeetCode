using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.HashMap
{
    /*Contains Duplicate II
     * 
     * Given an integer array nums and an integer k, return true if there are two distinct indices i and j in the array such that
     * nums[i] == nums[j] and abs(i - j) <= k.
     * 
     * Example 1:

            Input: nums = [1,2,3,1], k = 3
            Output: true
       Example 2:

            Input: nums = [1,0,1,1], k = 1
            Output: true
       Example 3:

            Input: nums = [1,2,3,1,2,3], k = 2
            Output: false
     * 
     * 
     * 
     */
    internal class ContainsDuplicateII
    {
        public bool ContainsNearbyDuplicate(int[] nums, int k)
        {
            Dictionary<int, int> map = new Dictionary<int, int>();
            for(int i=0;i< nums.Length; i++)
            {
                if (map.ContainsKey(nums[i]))
                {
                    if (i - map[nums[i]] <= k)
                        return true;
                }
                //update the latest index of nums[i]
                map[nums[i]] = i;
            }
            return false;
        }
        public static void Main(string[] args)
        {
            ContainsDuplicateII containsDuplicateII = new ContainsDuplicateII();
            int[] nums = { 1, 2, 3, 1 };
            int k = 3;
            containsDuplicateII.ContainsNearbyDuplicate(nums, k);
        }
    }
}
