using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Assignments
{
    class NoOfIlands
    {
        static int[][] directions = { new int[] { -1, 0 }, new int[] { 0, -1 }, new int[] { 1, 0 }, new int[] { 0, 1 } };
        static int NoOfIlands1(char[][] grid)
        {
            int formedIslandCount = 0;
            int m = grid.Length;
            int n = grid[0].Length;
            int island = 0;
            for(int i=0;i<m;i++)
            {
                for(int j=0;j<n;j++)
                {
                    if (grid[i][j] == '1')
                    {
                        island++;
                        BFS(grid, i, j, m, n);
                    }
                }
            }
            //Queue<int> queue = new Queue<int>();
            //for(int i = 0; i < m; i++)
            //{
            //    for(int j=0;j<n;j++)
            //    {
            //        if(grid[i][j] == '1')
            //        {
            //            queue.Enqueue(i*n +j);
            //        }
            //    }
            //}

            //bool[] vis = new bool[20];
            //while(queue.Count>0 && island > 0)
            //{
            //    for (int i = 0; i < queue.Count; i++)
            //    {
            //        int num = queue.Dequeue(), row = num / n, col = num % n;
            //        foreach (int[] direction in directions)
            //        {
            //            if (vis[num] == false)
            //            {
            //                int x = direction[0] + row, y = direction[1] + col;
            //                if (x > -1 && y > -1 && x < m && y < n && grid[x][y] == '1')
            //                {
            //                    vis[num] = true;
            //                    island--;
            //                }
            //            }
            //        }
            //    }
                
                //formedIslandCount++;
            //}
            return island;
        }

        static void BFS(char[][] grid, int i, int j, int m, int n)
        {
            Queue<int> queue = new Queue<int>();
            queue.Enqueue(i*n +j);
            grid[i][j] = '0'; //visited

            while (queue.Count > 0)
            {
                int num = queue.Dequeue(), row = num / n, col = num % n;
                foreach (int[] direction in directions)
                {
                    int x = direction[0] + row, y = direction[1] + col;
                    if (x > -1 && y > -1 && x < m && y < n && grid[x][y] == '1')
                    {
                        queue.Enqueue(x*n +y);
                        grid[x][y] = '0';
                    }
                }
            }
        }
        public static void Main(string[] args)
        {
            //char[][] grid = new char[][]
            //{
            //    new char[] {'1', '1', '1', '1', '0'},
            //    new char[] {'1', '1', '0', '1','0' },
            //    new char[] {'1', '1', '0', '0','0' },
            //    new char[] {'0', '0', '0', '0', '0'}
            //};
            char[][] grid = new char[][]
            {
                new char[] {'1', '1', '0', '0', '0'},
                new char[] {'1', '1', '0', '0','0' },
                new char[] {'0', '0', '1', '0','0' },
                new char[] {'0', '0', '0', '1', '1'}
            };
            int res =  NoOfIlands1(grid);
            Console.WriteLine(res);
            Console.ReadLine();
        }
    }
}
