using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class DetectCycle_2
    {
        public class Node
        {
            public int data;
            public Node next;
            public Node(int data, Node next=null)
            {
                this.data = data;
                this.next=next;
            }
        }
        public class InsertLinkedList
        {
            public Node head;
            public void InsertAtFront(int data)
            {
                Node newNode = new Node(data);
                newNode.next=head;
                head=newNode;
            }
            public void CreateCycle(int position, InsertLinkedList newNode)
            {
                int count = 0;
                Node temp = head;
                Node CycleNode = null;
                while (temp.next != null)
                {
                    if(count == position)
                    {
                        CycleNode=temp; //Found the point for cycle
                    }
                    count++;
                    temp = temp.next;
                }
                temp.next=CycleNode;
            }
            public bool DetectCycle(Node head) 
            { 
                Node slow = head;
                Node fast = head;
                while(slow!=null && fast.next != null)
                {
                    slow = slow.next;
                    fast = fast.next.next;
                    if (slow == fast)
                    {
                        return true;
                    }
                }
                return false;
            }
        }

        public static void Main(string[] args)
        {
            InsertLinkedList insertLinkedList = new InsertLinkedList();
            insertLinkedList.InsertAtFront(1);
            insertLinkedList.InsertAtFront(2);
            insertLinkedList.InsertAtFront(3);
            insertLinkedList.InsertAtFront(4);
            insertLinkedList.InsertAtFront(5);
            insertLinkedList.InsertAtFront(6);

            insertLinkedList.CreateCycle(3, insertLinkedList);
            insertLinkedList.DetectCycle(insertLinkedList.head);
        }
    }
}
