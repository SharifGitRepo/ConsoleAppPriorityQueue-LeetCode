using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Tree_BFS
{
    internal class BinaryTreeRightSideView
    {
        class TreeNode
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
        static IList<int> RightSideView(TreeNode root)
        {
            var result = new List<int>();

            if (root == null) return result;

            var queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while (queue.Count > 0)
            {
                int size = queue.Count;          // nodes at current level

                for (int i = 0; i < size; i++)
                {
                    TreeNode node = queue.Dequeue();

                    // last node in this level = rightmost ✅
                    if (i == size - 1)
                        result.Add(node.val);

                    if (node.left != null) queue.Enqueue(node.left);
                    if (node.right != null) queue.Enqueue(node.right);
                }
            }

            return result;
        }
        public static void Main(string[] args)
        {
            TreeNode root = new TreeNode(1,
                new TreeNode(2,
                  null,
                  new TreeNode(5)
                ),
                new TreeNode(3,
                 null,
                 new TreeNode(4)
                )
                );
            RightSideView(root);
            Console.ReadLine();
        }
    }
}
