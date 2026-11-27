using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Intervals
{/*Summary Ranges
  * You are given a sorted unique integer array nums.
  * 
  * A range [a,b] is the set of all integers from a to b (inclusive)
  * 
  * Return the samllest shortest list of ranges that cover all the members in the array exactly. That is, each element of nums is covered by 
  * exactly one of the ranges, and there is no integer x such that x is one of the ranges but not in nums.
  * 
  * Each range [a,b] in the list should be output as:
  * 
  * "a -> b" if a != b
  * "a" if a == b
  * 
  * Example 1:

        Input: nums = [0,1,2,4,5,7]
        Output: ["0->2","4->5","7"]
        Explanation: The ranges are:
        [0,2] --> "0->2"
        [4,5] --> "4->5"
        [7,7] --> "7"

 Example 2:

        Input: nums = [0,2,3,4,6,8,9]
        Output: ["0","2->4","6","8->9"]
        Explanation: The ranges are:
        [0,0] --> "0"
        [2,4] --> "2->4"
        [6,6] --> "6"
        [8,9] --> "8->9"
  * 
  */
    internal class SummaryRanges
    {
        public IList<string> SummarRanges(int[] nums)
        {
            List<string> result = new List<string>();

            if (nums == null || nums.Length == 0)
                return result;

            int start = nums[0];

            for(int i =1; i <= nums.Length; i++)
            {
                // End of array OR break in consecutive sequence
                if (i == nums.Length || nums[i] != nums[i-1]+1)
                {
                    if (start == nums[i - 1])
                        result.Add(start.ToString());
                    else
                        result.Add(start + "->" + nums[i - 1]);

                    // Start a new range
                    if (i < nums.Length)
                        start = nums[i];
                }
            }
            return result;
        }
        public static void Main(string[] args)
        {
            SummaryRanges summaryRanges = new SummaryRanges();
            int[] nums = { 0, 2, 3, 4, 6, 8, 9 };
            summaryRanges.SummarRanges(nums);
        }
    }
}
