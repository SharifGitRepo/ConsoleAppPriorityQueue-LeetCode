using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.MergeOverlapping_Intervals
{
    class MergeOverlapInterval
    {
        public static void Main(string[] agrs)
        {
            int[] num1 = { 3, 4 };
            //int[][] nums =new int[][] 
            //{ 
            //  new int[]{ 1, 3 },
            //  new int[] { 2, 6 },
            //  new int[] {  8,9 },
            //  new int[] { 9, 11 },
            //  new int[]{ 8,10},
            //  new int[] { 2,4},
            //  new int[]{ 15,18},
            //  new int[]{ 16,17}
            //};
            //int[][] nums = new int[][]
            //{
            //  new int[]{ 1, 3 },
            //  new int[] { 2, 4 },
            //  new int[] { 6, 8 },
            //  new int[] { 9, 10 }    
            //};
            int[][] nums = new int[][]
            {
              new int[]{ 7, 8 },
              new int[] { 1, 5 },
              new int[] { 2, 4 },
              new int[] { 4, 6 }
            };
            Array.Sort(nums, (a, b) => a[0].CompareTo(b[0]));
            List<List<int>> res = new List<List<int>>();
            int start = 0;
            int end = 0;
            int count = 0;


            for (int i=0, j=1; i < nums.Length; i++,j++)
            {
                if (j == nums.Length)
                {
                    count = count + 1;
                    start = nums[i][0];
                    end = nums[i][1];
                    res.Add(new List<int> { start, end });
                    break;
                }
                    if (nums[j][0] < nums[i][1])
                    {
                    count = count + 1; 
                        //start = nums[i][0];
                    }
                   
                    else
                    {
                    //int k = 0;
                    //start = i - count;
                    start = nums[i - count][0];
                    end = nums[i][1];
                    res.Add(new List<int> { start, end });
                    count = 0;
                }
                }
        }
    }
}
