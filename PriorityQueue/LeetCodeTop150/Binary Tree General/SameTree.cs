using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Tree_General
{
    internal class SameTree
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

        public static bool IsSameTree(TreeNode p, TreeNode q)
        {

            // Case 1: both null → identical at this point
            if (p == null && q == null)
                return true;

            // Case 2: one null other not → different structure
            if (p == null || q == null)
                return false;

            // Case 3: values differ → not same
            if (p.val != q.val)
                return false;

            // Case 4: recurse both subtrees
            // Both left AND right must be same
            return IsSameTree(p.left, q.left)
                && IsSameTree(p.right, q.right);
        }

        public static void Main(string[] args)
        {
            // Test 1: Same trees → true
            //    1          1
            //   / \        / \
            //  2   3      2   3
            var p1 = new TreeNode(1,
                        new TreeNode(2),
                        new TreeNode(3));
            var q1 = new TreeNode(1,
                        new TreeNode(2),
                        new TreeNode(3));
            Console.WriteLine("Test 1: " + IsSameTree(p1, q1));
        }
    }
}
