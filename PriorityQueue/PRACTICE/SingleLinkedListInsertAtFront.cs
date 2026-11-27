using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class SingleLinkedListInsertAtFront
    {
        public class Node
        {
            public int data;
            public Node next = null;

            public Node(int data, Node next=null)
            {
                this.data = data;
                this.next = next;
            }
        }
        public class InsertAtFront
        {
            public Node head;
            public void InsertAtTheFront(int data)
            {
                Node newNode = new Node(data);
                //if(head ==null)
                //{
                //    head=newNode;
                //    return;
                //}
                newNode.next=head;
                head=newNode;
            }

            public bool CycleDetected(Node head)
            {
                Node slow = head;
                Node fast = head;
                while (fast != null && fast.next != null)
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
            // Helper method to create a cycle manually for testing
            public void CreateCycle(int position)
            {
                if (position <= 0)
                    return;

                Node temp = head;
                Node cycleNode = null;
                int count = 1;

                while(temp.next !=null)
                {
                    if(count == position)
                    {
                        cycleNode=temp; //mark the node to connect back
                    }
                    temp = temp.next;
                    count++;
                }
                if(cycleNode != null)
                {
                    temp.next=cycleNode; //make the last node point to the mark node for cycle
                }
            }
        }
  
        
        public static void Main(string[] args)
        {
            InsertAtFront insertAtFront = new InsertAtFront();
            insertAtFront.InsertAtTheFront(1);
            insertAtFront.InsertAtTheFront(2);
            insertAtFront.InsertAtTheFront(3);
            insertAtFront.InsertAtTheFront(4);
            insertAtFront.InsertAtTheFront(5);
            insertAtFront.InsertAtTheFront(3);
            //insertAtFront.InsertAtTheFront(4);
            //insertAtFront.InsertAtTheFront(5);

            insertAtFront.CreateCycle(4);
            bool isCycle = insertAtFront.CycleDetected(insertAtFront.head);
         }
    }
}
