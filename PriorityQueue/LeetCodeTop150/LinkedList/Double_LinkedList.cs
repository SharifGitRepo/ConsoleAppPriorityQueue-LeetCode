using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    class Double_LinkedList
    {
        class DNode
        {
            public int data;
            public DNode Next;
            public DNode Previous;

            public DNode(int d)
            {
                data=d;
                Next = null;
                Previous = null;
            }
        }

        class DoubleLinkedList
        {
            public DNode head;
        }
        static void InsertFirst(DoubleLinkedList doubleLinkedList, int new_data)
        {
            DNode new_node = new DNode(new_data);
             new_node.Next=doubleLinkedList.head;
             new_node.Previous = null;
            if (doubleLinkedList.head != null)
            {
                doubleLinkedList.head.Previous = new_node;
            }
             doubleLinkedList.head=new_node;
        }
        public static void Main(string[] args)
        {
            DoubleLinkedList doubleLinkedList = new DoubleLinkedList();
            InsertFirst(doubleLinkedList, 10);
            InsertFirst(doubleLinkedList, 20);
        }
    }
}
