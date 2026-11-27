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
        public TreeNode(int val = 0, TreeNode left = null,
                                     TreeNode right = null)
        {
            this.val = val;
            this.left = left;
            this.right = right;
        }
    }
    internal class SymmetricTree
    {
        public static bool IsSymmetric(TreeNode root)
        {
            if (root == null)
                return true;

            return IsMirror(root.left, root.right);
        }
        private static bool IsMirror(TreeNode left, TreeNode right)
        {
            if (left == null && right == null)
                return true;

            if (left == null || right == null)
                return false;

            return (left.val == right.val)
                && IsMirror(left.left, right.right)
                && IsMirror(left.right, right.left);


            // <!  We can use thsi code also, both are same.>
            //if(p.val != q.val)
            //    return false;

            //return  IsMirror(left.left, right.right)
            //   && IsMirror(left.right, right.left);
        }

        public static void Main(string[] args)
        {
            // Build this tree manually:
            //        1                         
            //       /  \
            //      2     2
            //     / \   /  \
            //    3   4  4   3

            //        1
            //       /  \
            //      2     2
            //      \      \
            //       3       3
            // Expected depth = 3

            TreeNode root = new TreeNode(1,
                new TreeNode(2,
                new TreeNode(3),
                new TreeNode(4)
                ),
                new TreeNode(2,
                    new TreeNode(4),
                    new TreeNode(3)
                )
            );

            IsSymmetric(root);
        }
    }
}
