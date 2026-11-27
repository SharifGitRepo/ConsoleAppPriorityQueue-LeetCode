using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    class SingleLinkedListInsertAtLast
    {
        class Node
        {
            public int data;
            public Node next;

            public Node(int d)
            {
                data = d;
                next = null;
            }
        }
        class SingleLinkedList
        {
            internal Node head;
        }
        static void InsertLast(SingleLinkedList singleLinkedList, int new_data)
        {
            Node new_node = new Node(new_data);
            if (singleLinkedList.head == null)
            {
                singleLinkedList.head=new_node;
                return;
            }

            Node last_node = GetLastNode(singleLinkedList);
            last_node.next=new_node;
        }

        static Node GetLastNode(SingleLinkedList singleLinkedList)
        {
            Node temp = singleLinkedList.head;
            while (temp.next != null)
            {
                temp = temp.next;
            }
            return temp;
        }
        public static void Main(string[] args)
        {
            SingleLinkedList singleLinkedList = new SingleLinkedList();
            InsertLast(singleLinkedList, 23);
            InsertLast(singleLinkedList, 12);
            InsertLast(singleLinkedList, 32);
        }
    }
}
