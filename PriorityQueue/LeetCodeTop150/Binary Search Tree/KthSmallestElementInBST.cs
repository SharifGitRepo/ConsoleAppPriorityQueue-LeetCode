using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Search_Tree
{
    internal class KthSmallestElementInBST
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

        static List<int> list = new List<int>();
        static int KthSmallest(TreeNode root, int k)
        {
            Inorder(root);
            return list[k - 1];
        }

        private static void Inorder(TreeNode node)
        {
            if (node == null)
                return;

            Inorder(node.left);
            list.Add(node.val);
            Inorder(node.right);
        }
        public static void Main(string[] args)
        {
            TreeNode root = new TreeNode(3,
                 new TreeNode(1,
                   null,
                   new TreeNode(2)
                 ),
                 new TreeNode(4)
                );
            KthSmallest(root, 1);
        }
    }
}
