using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Tree_BFS
{
    internal class AvgLevelsInBinaryTree
    {
        public class TreeNode
        {
            public int val;
            public TreeNode left;
            public TreeNode right;
            public TreeNode(int val, TreeNode left = null, TreeNode right = null)
            {
                this.val = val;
                this.left = left;
                this.right = right;
            }
        }

        public static IList<double> AverageOfLevels(TreeNode root)
        {
            if (root == null)
                return null;

            var queue = new Queue<TreeNode>();
            List<double> result = new List<double>();

            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                int size = queue.Count; //this identifies the level
                double sum = 0;

                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();
                    sum = sum + node.val;

                    if (node.left != null)
                        queue.Enqueue(node.left);
                    if (node.right != null)
                        queue.Enqueue(node.right);
                }

                result.Add(sum / size);
            }
            return result;
        }
        public static void Main(string[] args)
        {
            TreeNode root = new TreeNode(3,
                new TreeNode(9),
                new TreeNode(20,
                  new TreeNode(15),
                  new TreeNode(7)
                )
            );
            AverageOfLevels(root);
        }
    }
}
