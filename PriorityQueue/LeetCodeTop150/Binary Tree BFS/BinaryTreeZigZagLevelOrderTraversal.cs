using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.Binary_Tree_BFS
{
    internal class BinaryTreeZigZagLevelOrderTraversal
    {
        class TreeNode
        {
            public int val;
            public TreeNode left;
            public TreeNode right;
            public TreeNode(int val, TreeNode left=null,TreeNode right=null)
            {
                this.val = val;
                this.left = left;
                this.right = right;
            }
        }

        static IList<IList<int>> ZigzagLevelOrder(TreeNode root)
        {
            var result = new List<IList<int>>();
            if (root == null)
                return result;

            var queue = new Queue<TreeNode>();
            queue.Enqueue(root);
            int levelNum = 0;

            while(queue.Count > 0)
            {
                int size = queue.Count;
                var level = new List<int>();
                for(int i=0;i<size;i++)
                {
                    var node = queue.Dequeue();
                    level.Add(node.val);

                    if (node.left != null)
                        queue.Enqueue(node.left);
                    if (node.right != null)
                        queue.Enqueue(node.right);

                }

                if (levelNum % 2 != 0)
                    level.Reverse();
                result.Add(level);
                levelNum++;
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
            ZigzagLevelOrder(root);
        }
    }
}
