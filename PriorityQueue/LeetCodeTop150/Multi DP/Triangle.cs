using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.Multi_DP
{
    internal class Triangle
    {
        public static int MinimumTotal(IList<IList<int>> triangle)
        {
            //int total = 0;
            //for(int i=0;i<triangle.Count;i++)
            //{
            //    total = total + triangle[i].Min();
            //}
            //return total;
            int n = triangle.Count;
            int[] dp = new int[n];
            for (int j = 0; j < n; j++)
                dp[j] = triangle[n - 1][j];  //start dp last row unchanged

            for(int i=n-2; i>=0;i--)  //walk upward from 2nd to last row
            {
                for(int j=0;j<= i; j++) //row i has i+1 cells
                {
                    dp[j] = triangle[i][j] + Math.Min(dp[j], dp[j + 1]);
                }
            }
            return dp[0];
        }
        public static void Main(string[] args)
        {
            IList<IList<int>> trian = new List<IList<int>>();

            List<int> test = new List<int>();
            test.Add(-1);
            List<int> test1 = new List<int>();
            test1.Add(2);
            test1.Add(3);

            List<int> test2 = new List<int>();
            test2.Add(1);
            test2.Add(-1);
            test2.Add(-3);

            trian.Add(test);
            trian.Add(test1);
            trian.Add(test2);

            MinimumTotal(trian);
        }
    }
}
