using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Tree
{
    class Node
    {
        public int Value;
        public Node Left, Right;

        public Node(int value)
        {
            Value = value;
            Left = Right = null;
        }
    }

    class Program
    {
        static int CountOfNodes(Node root, out int leftCount, out int rightCount)
        {
            if (root == null)
            {
                leftCount = rightCount = 0;
                return 0;
            }

            // Recursively get counts of left and right subtrees
            int leftSubtreeCount = CountOfNodes(root.Left, out int leftSubLeft, out int leftSubRight);
            int rightSubtreeCount = CountOfNodes(root.Right, out int rightSubLeft, out int rightSubRight);

            // Assign values to leftCount and rightCount
            leftCount = leftSubtreeCount;
            rightCount = rightSubtreeCount;

            return leftCount + rightCount + 1; // Total count including root
        }

        static void Main()
        {
            // Constructing a sample binary tree
            Node root = new Node(1);
            root.Left = new Node(2);
            root.Right = new Node(3);
            root.Left.Left = new Node(4);
            root.Left.Right = new Node(5);
            root.Right.Right = new Node(6);

            int totalNodes = CountOfNodes(root, out int leftCount, out int rightCount);

            Console.WriteLine($"Total Nodes: {totalNodes}");
            Console.WriteLine($"Left Subtree Count: {leftCount}");
            Console.WriteLine($"Right Subtree Count: {rightCount}");
        }
    }
}
