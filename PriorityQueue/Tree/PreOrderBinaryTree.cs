using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel.Design.Serialization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Tree
{
    class PreOrderBinaryTree
    {
        public int number;
        class Node
        {
            public int data;
            public Node left;
            public Node right;

            public Node(int data)
            {
                this.data = data;
                this.left = null;
                this.right = null;
            }
        }
        class BinaryTree
        {
            public int idx=-1;
            public Node CreateTree(int[] node)
            {
                idx++;
                if (node[idx] == -1)
                {
                    return null;
                }
                Node newNode = new Node(node[idx]);
                newNode.left = CreateTree(node);
                newNode.right = CreateTree(node);
                return newNode;
            }
        }
        static void Preorder(Node root)
        {
            if(root == null)
            {
                return;
            }
            Console.WriteLine(root.data);
            Preorder(root.left);
            Preorder(root.right);
        }
        static void Inorder(Node root)
        {
            if(root == null)
            {
                return;
            }
            Inorder(root.left);
            Console.WriteLine(root.data);
            Inorder(root.right);
        }
        static void Postorder(Node root)
        {
            if (root == null)
            {
                return;
            }
            Postorder(root.left);
            Postorder(root.right);
            Console.WriteLine(root.data);
        }
        static void LevelOrder(Node root)
        {
            Queue<Node> queue = new Queue<Node>();
            queue.Enqueue(root);
            queue.Enqueue(null);

            while (queue.Count > 0)
            {
                Node currNode = queue.Dequeue();
                if (currNode == null)
                {
                    Console.WriteLine();
                    if (queue.Count == 0)
                    {
                        break;
                    }
                    else
                    {
                        queue.Enqueue(null);
                    }
                }
                else
                {
                    Console.Write(currNode.data);
                    if (currNode.left != null)
                    {
                        queue.Enqueue(currNode.left);
                    }
                    if (currNode.right != null)
                    {
                        queue.Enqueue(currNode.right);
                    }
                }
            }
        }
        static int CountOfNodes(Node root)
        {
            if (root == null)
            {
                return 0;
            }
          int  leftCount =  CountOfNodes(root.left);
          int  rightCount =   CountOfNodes(root.right);
          return leftCount + rightCount + 1;
        }
        static int SumOfnodes(Node root)
        {
            if (root == null) 
            {
                return 0;
            }
            int sumOfLeftNode = SumOfnodes(root.left);
            int sumOfRightNodes = SumOfnodes(root.right);
            return sumOfLeftNode + sumOfRightNodes + root.data;
        }
        static int HeightOfTree(Node root)
        {
            if (root == null)
            {
                return 0;
            }
            int leftHeight= HeightOfTree(root.left);
            int rightHeight = HeightOfTree(root.right);
            int finalHeight = Math.Max(leftHeight, rightHeight);
            return finalHeight + 1;
        }
        static int DiameterOfTree(Node root)
        {
            if(root == null)
            {
                return 0;
            }
            int leftSubTreeDiameter = DiameterOfTree(root.left);
            int rightSubTreeDiameter = DiameterOfTree(root.right);
            int heightOfTree = HeightOfTree(root.left) + HeightOfTree(root.right) + 1;
            return Math.Max(heightOfTree, Math.Max(leftSubTreeDiameter, rightSubTreeDiameter));
        }
        static void Main(string[] args)
        {
            //int[] node = { 5, 1, 3, 4, 2, 7 };
            int[] node = {1,2,4,-1,-1,5,-1,-1,3,-1,6,-1,-1 };
            BinaryTree binaryTree = new BinaryTree();
            Node node1 = binaryTree.CreateTree(node);
            //Preorder(node1);
            //Inorder(node1);
            //Postorder(node1);
            //LevelOrder(node1);
            //int Count = CountOfNodes(node1);
            //int sumOfNodes = SumOfnodes(node1);
            //int heightOfTheTree = HeightOfTree(node1);
            //int diameterOfTree = DiameterOfTree(node1);
        }
    }
}
