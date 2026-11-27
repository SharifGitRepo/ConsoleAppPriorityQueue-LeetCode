using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Search_Tree
{
    internal class MinimumAbsoluteDifferenceInBST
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
        static int minDiff = int.MaxValue;
        static int prevVal = -1;//previous node val
        static int GetMinimumDifference(TreeNode root)
        {
            Inorder(root);
            return minDiff;
        }
        private static void Inorder(TreeNode node)
        {
            if(node == null) 
                return;

            Inorder(node.left);    //go left

            if(prevVal != -1)      //if prev exist
            {
                int diff = node.val - prevVal;//current - prev
                minDiff = Math.Min(minDiff, diff);//update min
            }

            prevVal = node.val;//update previous
            Inorder(node.right);
        }

        public static void Main(string[] args)
        {
            TreeNode root = new TreeNode(4,
                new TreeNode(2,
                  new TreeNode(1),
                  new TreeNode(3)
                ),
                new TreeNode(6)
                );
            GetMinimumDifference(root);
        }
    }
}
