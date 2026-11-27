using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.Graph_BFS
{
    internal class SnakeAndLadder_1
    {

        public static int SnakeAndLadder(int[][] board)
        {
            int n = board.Length;
            int Total = n * n;

            //Convert sqare number -> board[row][column]
            int GetBoardValue(int square)
            {
                int s = square - 1; //0-indexed
                int rowFromBot = s / n; //row from bottom
                int col = s % n;//col from left

                if (rowFromBot % 2 == 1)   //odd row -> reverse
                    col = n - 1 - col;

                int actualRow = n - 1 - rowFromBot; //flip  to actual row
                return board[actualRow][col];
            }

            //BFS minimumdice roll
            var visited = new HashSet<int>();
            var queue = new Queue<int>();


            queue.Enqueue(1);
            visited.Add(1);
            int rolls = 0;

            while(queue.Count > 0)
            {
                int size = queue.Count; //current level
                for(int i = 0; i < size; i++)
                {
                    int curr = queue.Dequeue();
                    if (curr == Total)
                        return rolls;     //reached n2

                    //try all 6 dice outcomes

                }

            }
        }

    }
}
