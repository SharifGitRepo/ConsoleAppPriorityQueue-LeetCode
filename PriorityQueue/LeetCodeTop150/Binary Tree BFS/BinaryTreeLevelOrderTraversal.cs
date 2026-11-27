using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Tree_BFS
{
    internal class BinaryTreeLevelOrderTraversal
    {
        class TreeNode
        {
            public int val;
            public TreeNode left;
            public TreeNode right;
            public TreeNode(int val, TreeNode left=null, TreeNode right=null)
            {
                this.val = val;
                this.left = left;
                this.right = right;
            }
        }

        static IList<IList<int>> LevelOrder(TreeNode root)
        {
            var result = new List<IList<int>>();
            if (root == null)
                return result;

            var queue = new Queue<TreeNode>();
            queue.Enqueue(root);

            while(queue.Count>0)
            {
                int size = queue.Count; // identifies each level
                var level = new List<int>(); //one list per level

                for(int i=0;i<size;i++)
                {
                    TreeNode node = queue.Dequeue();
                    level.Add(node.val); //added to level list

                    if (node.left != null)
                        queue.Enqueue(node.left);
                    if (node.right != null)
                        queue.Enqueue(node.right);
                }
                result.Add(level);  //Add level to main list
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
            LevelOrder(root);
        }
    }
}
