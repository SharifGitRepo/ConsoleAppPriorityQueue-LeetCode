using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Intervals
{
    /*Insert Intervals
     * You are gien an array of non-overlapping intervals where intervals[i] = [start i, end i] represent the start and the end of the ith intervals is sorted in ascending order by start i.
     * you are also given an interval newInterval =[strat, end] that represent start and end of another interval.
     * 
     * Insert newInterval into intervals such that intervals is still sorted in ascending order by start i. and intervals still does not have any overlapping intervals. (merge overlapping intervals if necessary)
     * 
     * Return intervals after the insertion.
     * 
     * Note: You do not need to modify intervals in-place. You can make a new array and return it.
     * 
     * 
     * Example 1:

            Input: intervals = [[1,3],[6,9]], newInterval = [2,5]
            Output: [[1,5],[6,9]]

      Example 2:

            Input: intervals = [[1,2],[3,5],[6,7],[8,10],[12,16]], newInterval = [4,8]
            Output: [[1,2],[3,10],[12,16]]
            Explanation: Because the new interval [4,8] overlaps with [3,5],[6,7],[8,10].
     * 
     * 
     * 
     */
    internal class InsertIntervals
    {
        public int[][] Insert(int[][] intervals, int[] newInterval)
        {
            List<int[]> result = new List<int[]>();
            int i = 0;
            int n = intervals.Length;

            //Add all intervals before newIntervals
            while(i < n && intervals[i][1] < newInterval[0] )
            {
                result.Add(intervals[i]);
                i++;
            }

            //Merge all overlapping intervals
            while(i < n && intervals[i][0] <= newInterval[1])
            {
                newInterval[0] = Math.Min(newInterval[0], intervals[i][0]);
                newInterval[1] = Math.Max(newInterval[1], intervals[i][1]);
                i++;
            }
            result.Add(newInterval);

            while(i < n)
            {
                result.Add(intervals[i]);
                i++;
            }
            return result.ToArray() ;
        }
        public static void Main(string[] args)
        {
            InsertIntervals insertIntervals = new InsertIntervals();
            int[][] intervals = { new int[] { 1, 3 }, new int[] { 6, 9 } };
            int[] newInterval = { 2, 5 };
            insertIntervals.Insert(intervals, newInterval);
        }
    }
}
