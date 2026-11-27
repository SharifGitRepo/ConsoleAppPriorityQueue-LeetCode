using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    class DouldLinkedListInsertLast
    {
        class DNode
        {
            public int data;
            public DNode Next;
            public DNode Previous;
            public DNode(int d)
            {
                data=d;
                Previous = null;
                Next = null;
            }
        }
        class DoubleLinkedList
        {
            public DNode head;
        }
        
       static void InsertLast(DoubleLinkedList doubleLinkedList, int new_data)
        {
            DNode new_node= new DNode(new_data);
            //doubleLinkedList.head=new_node;

            if(doubleLinkedList.head == null)
            {
                new_node.Previous = null;
                doubleLinkedList.head = new_node;
                return;
            }

            DNode last_node = GetLastNode(doubleLinkedList);
            last_node.Next=new_node;
            new_node.Previous=last_node;
        }

        static DNode GetLastNode(DoubleLinkedList doubleLinkedList)
        {
            DNode temp = doubleLinkedList.head;
            while (temp.Next!= null)
            {
                temp = temp.Next;
            }
            return temp;
        }
        public static void Main(string[] args)
        {
            DoubleLinkedList d = new DoubleLinkedList();
            InsertLast(d, 10);
            InsertLast(d, 20);
        }
    }
}
