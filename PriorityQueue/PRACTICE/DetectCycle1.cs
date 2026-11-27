using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class DetectCycle1
    {
        //Create a LinkedList Node
        public class Node
        {
            public int data;
            public Node next;

            public Node(int data, Node next=null)
            {
                this.data = data;
                this.next = next;
            }
        }

        //Insert into the LinkedList
        class SingleLinkedList
        {
            public Node head;

            public void InsertNode(SingleLinkedList singleLinkedList, int data)
            {
                Node newNode = new Node(data);
                newNode.next = singleLinkedList.head;
                singleLinkedList.head = newNode;
            }
        }
        public static void Main(string[] args)
        {
            //Node node = new Node(7);
            SingleLinkedList singleLinkedList = new SingleLinkedList();
            singleLinkedList.InsertNode(singleLinkedList, 23);
            singleLinkedList.InsertNode(singleLinkedList, 29);
        }
    }
}
