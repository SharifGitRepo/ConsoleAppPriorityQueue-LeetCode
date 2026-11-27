using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Assignments
{
    internal class RottenOrange
    {
        private static int[][] directions = { new int[]{ -1, 0 },new int[] { 0, -1 },new int[] { 1, 0 },new int[] { 0, 1 } };
        static int RottenOrange1(int[][] grid)
        {
            int m = grid.Length;
            int n = grid[0].Length;
            int freshOrange = 0;
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (grid[i][j] == 1)
                    {
                        freshOrange++;
                    }
                }
            }

            Queue<int> q = new Queue<int>();
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (grid[i][j] == 2)
                    {
                        q.Enqueue(i * n + j);
                    }
                }
            }
            int minutes = 0;
            while (q.Count > 0 && freshOrange > 0)
            {
                for (int i = 0; i < q.Count; i++)
                {
                    int num = q.Dequeue(), row = num / n, col = num % n;
                    foreach(int[] direction in directions)
                    {
                        int x= direction[0] + row, y= direction[1] + col;
                        //int x= direction +row, y=direction
                        if(x >-1 && y >-1 && x<m && y<n && grid[x][y] == 1)
                        {
                            q.Enqueue(x* n + y);
                            --freshOrange;
                            grid[x][y] = 2;
                        }
                    }
                }
                ++minutes;
            }
            return freshOrange==0? minutes: -1;
        }
        public static void Main(string[] args)
        {
            int[][] grid = new int[][]
            {
                new int[] {2, 1, 1},
                new int[] {1, 1, 0},
                new int[] {0, 1, 1}
            };
            //int[][] grid = new int[][]
            //    {
            //      new int[] {2, 1, 1},
            //      new int[] {0, 1, 1},
            //      new int[] {1, 0, 1}
            //    };
            int res =  RottenOrange1(grid);
            Console.WriteLine(res);
            Console.ReadLine();
        }
    }
}
