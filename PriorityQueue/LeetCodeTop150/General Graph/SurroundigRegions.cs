using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.General_Graph
{
    internal class SurroundigRegions
    {
        public static void Solve(char[][] board)
        {
            int m = board.Length;
            int n = board[0].Length;

            //Step1 &2: DFS from all border 'O' s mark as 'S'
            for (int i = 0; i < m; i++)
            {
                if (board[i][0] == 'O')
                    DFS(board, i, 0);  //left border
                if (board[i][n - 1] == 'O')
                    DFS(board, i, n - 1); //right border
            }
            for (int j = 0; j < n; j++)
            {
                if (board[0][j] == 'O')
                    DFS(board, 0, j); //top border
                if (board[m - 1][j] == 'O')
                    DFS(board, m - 1, j); //bottom border
            }
            //Step 3 & 4 flip surrounded O to X and restore S to O
            for (int i = 0; i < m; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (board[i][j] == 'O')
                        board[i][j] = 'X';  //surrounded capture
                    if (board[i][j] == 'S')
                        board[i][j] = 'O'; //safe -> restore
                }
            }
        }
        private static void DFS(char[][] board, int i, int j)
        {
            if (i < 0 || j < 0 || i >= board.Length || j >= board[i].Length)
                return;

            if (board[i][j] != 'O')
                return;

            board[i][j] = 'S';

            DFS(board, i + 1, j);
            DFS(board, i - 1, j);
            DFS(board, i, j + 1);
            DFS(board, i, j - 1);
        }
        public static void Main(string[] args)
        {

            string s = "pwwkew";
            int[] arr = { 2, 3, 1, 2, 4, 3 };
            string s1 = "madan";

            char[][] board = new char[][]
            {
            new char[]{'X','X','X','X' },
            new char[]{ 'X','O','O','X'},
            new char[]{ 'X','X','O','X'},
            new char[]{ 'X','O','X','X'}
            };
            Solve(board);
        }
    }
}
