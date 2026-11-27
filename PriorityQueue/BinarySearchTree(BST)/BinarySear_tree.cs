using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections;

namespace PriorityQueue.BinarySearchTree_BST_
{
    class BinarySear_tree
    {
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
            static Node CreateBST(Node root, int val)
            {
                if (root ==null)
                {
                    root = new Node(val);
                    return root;
                }
                
                if(root.data > val)
                {
                    root.left = CreateBST(root.left, val);
                }
                else
                {
                  root.right = CreateBST(root.right, val);
                }
                return root;
            }
        static void Inorder(Node root)
        {
            if(root == null)
            {
                return;
            }
            Inorder(root.left);
            Console.Write(root.data + " ");
            Inorder(root.right);
        }
        static bool SearchInBST(Node root, int val)
        {
            if (root == null)
            {
                return false;
            }
            if (root.data > val)
            {
               return SearchInBST(root.left, val);
            }
            else if (root.data < val)
            {
               return SearchInBST(root.right, val);
            }
            else
            {
               return true;
            }
        }
        //Delete a node from a BST.
        static Node DeleteNodeInSBT(Node root, int val)
        {
           if(root.data > val)
           {
               root.left = DeleteNodeInSBT(root.left, val);
           }
           else if(root.data < val)
           {
                root.right = DeleteNodeInSBT(root.right, val);
           }
           else
            {
                //Case 1:
                if(root.left == null && root.right == null)
                {
                    return null;
                }
                //Case 2: One children
                if(root.left ==null)                {
                    return root.right;
                }
                else if(root.right == null)
                {
                    return root.left;
                }
                //Case 3: Two children. Inorder successor
                Node IS = InorderSuccessor(root.right);
                root.data=IS.data;
                root.right=DeleteNodeInSBT(root.right, IS.data);
           }
            return root;
        }
        static Node InorderSuccessor(Node root)
        {
            while (root.left != null)
            {
                root = root.left;
            }
            return root;
        }
        static void PrintInRange(Node root, int x, int y)
        {
            if(root == null)
            {
                return;
            }
            if( root.data>=x && root.data <= y)
            {
                PrintInRange(root.left, x, y);
                Console.Write(root.data+" ");
                PrintInRange(root.right, x, y);
            }
            else if(root.data >= y)
            {
                PrintInRange(root.left, x, y);
            }
            else
            {
                PrintInRange(root.right, x, y);
            }
        }
        static void RootToLeafPath(Node root, ArrayList arrayList)
        {
            if (root == null)
            {
                return;
            }
            arrayList.Add(root.data);
            if(root.left ==null && root.right == null)
            {
                for(int i=0;i<arrayList.Count;i++)
                {
                    Console.Write(arrayList[i].ToString() + "->");
                }
                Console.WriteLine();
            }
            else
            {
                RootToLeafPath(root.left, arrayList);
                RootToLeafPath(root.right, arrayList);
            }
            arrayList.RemoveAt(arrayList.Count - 1);
        }
        public static void Main(string[] args)
        {
            //int[] values = { 5, 1, 3, 4, 2, 7 };
            int[] values = { 8, 5, 3, 1, 4, 6, 10, 11, 14 };
            Node root = null;
            for (int i = 0; i < values.Length; i++)
            {
                root= CreateBST(root, values[i]);
            }
            Inorder(root);
            //bool result = SearchInBST(root, 2);
            //if (result) {
            //    Console.WriteLine("Found");
            //}
            //else
            //{
            //    Console.WriteLine("Not Fund");
            //}
            //Console.WriteLine();
            //DeleteNodeInSBT(root, 5);
            //Inorder(root);
            Console.WriteLine();
            //PrintInRange(root, 6, 10);
            RootToLeafPath(root, new ArrayList());
        }
    }
}
