using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Intervals
{/*Merge Intervals
  * Given array of intervals where intervals[i] = [start i, end i], merge all overlapping ntervals and return an array of the non-overlapping intervals
  * that cover all the itervals in the input.
  * 
  * Example 1:

        Input: intervals = [[1,3],[2,6],[8,10],[15,18]]
        Output: [[1,6],[8,10],[15,18]]
        Explanation: Since intervals [1,3] and [2,6] overlap, merge them into [1,6].
  * 
  * 
  * Example 2:

        Input: intervals = [[1,4],[4,5]]
        Output: [[1,5]]
        Explanation: Intervals [1,4] and [4,5] are considered overlapping.
    Example 3:

        Input: intervals = [[4,7],[1,4]]
        Output: [[1,7]]
        Explanation: Intervals [1,4] and [4,7] are considered overlapping.
  * 
  */
    internal class MergeIntervals
    {
        public int[][] Merege(int[][] intervals)
        {
            if (intervals == null || intervals.Length == 0)
                return new int[0][];

            //Sort by start time
            Array.Sort(intervals, (a, b) => a[0].CompareTo(b[0]));

             List<int[]> result = new List<int[]>();
             int[] current = intervals[0];
             result.Add(current);

            for(int i=1;i<intervals.Length;i++)
            {
                int[] next = intervals[i];

                //Overlapping intervals
                if (next[0]<= current[1])
                {
                    current[1] = Math.Max(current[1], next[1]);
                }
                else
                {
                    current=next;
                    result.Add(current);
                }
            }
            return result.ToArray();
        }
        public static void Main(string[] args)
        {
            int[][] nums = { new int[]{ 1, 3}, new int[] { 2,6},new int[] { 8,10}, new int[]{ 15,18}  };
            MergeIntervals mergeIntervals = new MergeIntervals();
            mergeIntervals.Merege(nums);
        }
        
    }
}
