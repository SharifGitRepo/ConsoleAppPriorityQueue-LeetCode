using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class SingleLinkedList_1
    {
        public class Node
        {
            public int data;
            public Node next;

            public Node(int data, Node next=null)
            {
                this.data=data;
                this.next = next;
            }
        }
        public class SingleLinkedList
        {
            public Node head;
            //public Node next;
            //public void CreateSingleLinkedList(SingleLinkedList singleLinkedList ,int data)
            //{
            //    Node newNode = new Node(data);
            //    newNode.next = singleLinkedList.head;
            //    singleLinkedList. head = newNode;
            //}
            public void InsertAtEnd(SingleLinkedList singleLinkedList, int data)
            {
                Node newNode = new Node(data);
                if(head == null)
                {
                    head=newNode;
                    return;
                }
                Node current = head;
                while(current.next != null)
                {
                    current=current.next;
                }
                current.next=newNode;
            }
        }
        public static void Main(string[] args)
        {
            SingleLinkedList singleLinkedList = new SingleLinkedList();
            //singleLinkedList.CreateSingleLinkedList(singleLinkedList ,3);
            //singleLinkedList.CreateSingleLinkedList(singleLinkedList ,4);
            singleLinkedList.InsertAtEnd(singleLinkedList, 1);
            singleLinkedList.InsertAtEnd(singleLinkedList,2);
            singleLinkedList.InsertAtEnd(singleLinkedList, 3);
        }
    }
}
