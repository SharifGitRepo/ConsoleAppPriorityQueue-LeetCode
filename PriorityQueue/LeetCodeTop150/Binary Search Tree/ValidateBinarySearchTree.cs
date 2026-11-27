using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Search_Tree
{
    internal class ValidateBinarySearchTree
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
        static bool IsValidBST(TreeNode root)
        {
           return Validate(root, long.MinValue, long.MaxValue);
        }

        private static bool Validate(TreeNode node, long min, long max)
        {
            if (node == null)
                return true;

            // current node must be within range
            if (node.val <= min || node.val >= max)
                return false;             // out of range = invalid ❌

            // left  child → max becomes current node val
            // right child → min becomes current node val
            return Validate(node.left, min, node.val)  // ✅
                && Validate(node.right, node.val, max);      // ✅

        }

        public static void Main(string[] args)
        {
            TreeNode root = new TreeNode(2,
                new TreeNode(1),
                new TreeNode(3)
                );
            IsValidBST(root);
        }
    }
}
