using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.General_Graph
{
    internal class NumberOfIslands
    {
        public static int MinimumIslands(char[][] grid)
        {
            if (grid == null && grid.Length == 0)
                return 0;

            int count = 0;
            for (int i = 0; i < grid.Length; i++)
            {
                for (int j = 0; j < grid[i].Length; j++)
                {
                    if (grid[i][j] == '1')
                        count++;
                    DFS(grid, i, j);
                }
            }
            return count;
        }

        private static void DFS(char[][] grid, int i, int j)
        {
            if (i < 0 || j < 0 || i >= grid.Length || j >= grid[i].Length || grid[i][j] == '0')
                return;
            //Mark visited
            grid[i][j] = '0';

            DFS(grid, i + 1, j); // mode down
            DFS(grid, i - 1, j);//move up
            DFS(grid, i,j + 1);//move right
            DFS(grid, i, j - 1);//mode left
        }
        public static void Main(string[] args)
        {
            char[][] grid = new char[][]
            {
                new char[]{ '1','1','0','0','0'},
                new char[]{'1','1','0','0','0'},
                new char[] { '0','0','1','0','0'},
                new char[]{ '0','0','0','1','1'}
            };
           int NoOfIslands =  MinimumIslands(grid);
        }
    }
}
