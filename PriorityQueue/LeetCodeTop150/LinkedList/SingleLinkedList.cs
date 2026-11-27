using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    
    class Single_Linked_List1
    {
        class Node
        {
            public int data;
            public Node next;

            public Node(int d)
            {
                data=d;
                next = null;
            }
        }

        class SingleLinkedList
        {
            public Node head;
        }
        static void InserFirst(SingleLinkedList singleLinkedList, int new_data)
        {
            Node new_node = new Node(new_data);
            new_node.next = singleLinkedList.head;
            singleLinkedList.head=new_node;
        }
        public static void Main(string[] args)
        {
            SingleLinkedList singleLinkedList = new SingleLinkedList();
            InserFirst(singleLinkedList, 10);
            InserFirst(singleLinkedList, 20);
            InserFirst(singleLinkedList, 30);

        }
    }
}
