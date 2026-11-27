using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Tree_General
{
    internal class MaximumDepthBinaryTree
    {
        public class TreeNode
        {
            public int val;
            public TreeNode left;
            public TreeNode right;

            // ✅ Fixed constructor — "val" not "va"
            public TreeNode(int val, TreeNode left = null, TreeNode right = null)
            {
                this.val = val;
                this.left = left;
                this.right = right;
            }
        }

        public static int MaxDepth(TreeNode root)
        {
            if (root == null)
                return 0;

            int leftDepth = MaxDepth(root.left);
            int rightDepth = MaxDepth(root.right);

            return 1 + Math.Max(leftDepth, rightDepth);
        }

        public static void Main(string[] args)
        {
            // Build this tree manually:
            //        3
            //       / \
            //      9  20
            //        /  \
            //       15   7
            // Expected depth = 3

            TreeNode root = new TreeNode(3,
                new TreeNode(9),
                new TreeNode(20,
                    new TreeNode(15),
                    new TreeNode(7)
                )
            );

            int result = MaxDepth(root);
        }
    }
}
