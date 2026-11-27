using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Assignments
{
    class RottenOrage_1
    {
        private static int[][] directions = { new int[] { -1, 0 }, new int[] { 0, -1 }, new int[] { 1, 0 }, new int[] { 0, 1 } };
        static int RottenOrange1(int[][] grid)
        {
            int freshIsland = 0;
            int times=0;
            int m=grid.Length;
            int n = grid[0].Length;
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (grid[i][j] == 1)
                    {
                        freshIsland++; ;
                    }
                }
            }
            /*You are calling BFS() on each rotten orange (2) individually, which resets the cnt every time.
Instead, BFS should be performed on all initial rotten oranges at the same time (multi-source BFS).
             * 
             */
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (grid[i][j] == 2)
                    {
                        //times++;
                      times =  BFS(grid, m, n, i, j, freshIsland);
                    }
                }
            }
            return times;
        }
        static int BFS(int[][] grid, int m, int n, int i, int j, int freshCount)
        {
            int cnt = 0;
            Queue<int> q = new Queue<int>();
            q.Enqueue(i * n + j);
            while(q.Count > 0 && freshCount > 0)
            {
                for (int k = 0; k < q.Count; k++)
                {
                    int num = q.Dequeue(), row = num / n, col = num % n;
                    foreach (int[] direction in directions)
                    {
                        int x = direction[0] + row; int y = direction[1] + col;
                        if (x > -1 && y > -1 && x < m && y < n && grid[x][y] == 1)
                        {
                            q.Enqueue(x * n + y);
                            --freshCount;
                            grid[x][y] = 2;
                        }
                    }
                }
                cnt++;
            }
            return cnt;
        }
        public static void Main(string[] args)
        {
            int[][] grid = new int[][]
            {
                new int[] {2, 1, 1},
                new int[] {1, 1, 0},
                new int[] {0, 1, 1}
            };
          //  int[][] grid = new int[][]
          //{
          //      new int[] {2, 1, 1},
          //      new int[] {0, 1, 1},
          //      new int[] {1, 0, 1}
          //};
            int res = RottenOrange1(grid);
            Console.WriteLine(res);
            Console.ReadLine();
        }
    }
}
