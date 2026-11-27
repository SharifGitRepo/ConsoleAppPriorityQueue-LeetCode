using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.Divide___Conquer
{

    internal class SortedArray_To_BinarySearch
    {
        public class TreeNode
        {
            public int val;
            public TreeNode left;
            public TreeNode right;
            public TreeNode(int val, TreeNode left =null, TreeNode right=null)
            {
                this.val = val;
                this.left = left;
                this.right = right;
            }
        }

        public static TreeNode SortedArrayToBST(int[] nums)
        {
            return Build(nums, 0, nums.Length - 1);
        }

        private static TreeNode Build(int[] nums, int left, int right)
        {
            if (left > right) //base case empty range
                return null;

            int mid = left + (right - left) / 2; //Pick the middle as root

            TreeNode root = new TreeNode(nums[mid]);

            root.left = Build(nums, left, mid - 1); //left half -> left sub tree
            root.right = Build(nums, mid + 1, right);// right half -> right sub tree

            return root;
        }

        public static void Main(string[] args)
        {
            int[] nums = { -10, -3, 0, 5, 9 };
            SortedArrayToBST(nums);
        }
    }
}
