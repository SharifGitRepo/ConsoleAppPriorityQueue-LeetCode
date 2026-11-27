using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Tree_General
{
    public class TreeNode
    {
        public int val;
        public TreeNode left;
        public TreeNode right;
        public TreeNode(int val = 0, TreeNode left = null, TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }
    internal class InvertedBinaryTree
    {
        public static TreeNode InvertTree(TreeNode root)
        {
            if (root == null)
                return null;

            TreeNode temp = root.left;
            root.left = root.right;
            root.right = temp;

            InvertTree(root.left);
            InvertTree(root.right);

            return root;
        }

        public static void Main(string[] args)
        {
            // Build this tree manually:
            //        4                         
            //       /  \
            //      2     7
            //     / \   /  \
            //    1   3  6   9

             //       4
            //       /  \
            //      7     2
            //     / \   /  \
            //    9   6  3   1
            // Expected depth = 3

            TreeNode root = new TreeNode(4,
                new TreeNode(2,
                new TreeNode(1),
                new TreeNode(3)
                ),
                new TreeNode(7,
                    new TreeNode(6),
                    new TreeNode(9)
                )
            );

            InvertTree(root);
        }
    }
}
