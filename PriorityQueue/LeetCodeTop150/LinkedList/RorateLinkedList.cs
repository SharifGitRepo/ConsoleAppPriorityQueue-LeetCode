using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    internal class RorateLinkedList
    {
        //given the head of a linked list, rotate the list to the right by k places
        //k=2
        //1->2-3->4->5
        //rotate
        //5->1->2->3->4
        //4->5->1->2->3
        class Node
        {
            public int data;
            public Node next;
            public Node(int data, Node next = null)
            {
                this.data = data;
                this.next = next;
            }
        }

        static Node RotateRight(Node head, int k)
        {
            //Node TempList=head;
            //Node newNode = null;
            //for (int i = 0; i < k; i++)
            //{
            //    while (head.next != null)
            //    {
            //        head = head.next;
            //        //TempList = new Node(head.data, head.next);
            //    }
            //    head.next = TempList;
            //    newNode=TempList.next;
            //    TempList.next = null;
            //}
            //return newNode;
            if (head == null || head.next == null || k == 0)
                return head;
            //Find the length of the list
            int length = 1;
                Node tailNode = head;
                while(tailNode.next != null)
                {
                    tailNode = tailNode.next;
                    length++;
                }
            //Make it circular
            tailNode.next = head;

            //Steps to find the new tailNode
            int stepsToNewTail = length - (k % length);
            Node newTail = tailNode;
            while(stepsToNewTail-- > 0)
            {
                newTail = newTail.next;
            }

            Node newHead = newTail.next;
            newTail.next = null;

            return newHead;
        }

        public static void Main(string[] args)
        {
            Node list1 = new Node(1, new Node(2, new Node(3, new Node(4, new Node(5)))));

            list1 =  RotateRight(list1, 2);
        }
    }
}
