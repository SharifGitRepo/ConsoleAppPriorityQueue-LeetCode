    using System;
using System.Collections.Generic;
using System.Linq;
using System.Security;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    #region reverse entite linked list
    //internal class ReverseLinkedList
    //{
    //public class Node
    //{
    //    public int data;
    //    public Node next;

    //    public Node(int data, Node next = null)
    //    {
    //        this.data = data;
    //        this.next = next;
    //    }
    //}   

    //public class InsertAtFront
    //{
    //    public Node head;
    //}
    //public void InsertAtFrontF1(InsertAtFront node, int data)
    //{
    //    Node newNode = new Node(data);
    //    newNode.next      = node.head;
    //    node.head = newNode;
    //}

    //public Node ReverseList(Node head )
    //{
    //    Node prev = null;
    //    Node current = head;
    //     while(current !=null)
    //    {
    //        Node next=current.next;
    //        current.next = prev;
    //        prev=current;
    //        current=next;
    //    }
    //    return prev;
    //}
    //public static void Main(string[] args)
    //{
    //    InsertAtFront insertAtFront = new InsertAtFront();
    //    ReverseLinkedList reverseLinkedList = new ReverseLinkedList();
    //    reverseLinkedList.InsertAtFrontF1(insertAtFront, 1);
    //    reverseLinkedList.InsertAtFrontF1(insertAtFront, 2);
    //    reverseLinkedList.InsertAtFrontF1(insertAtFront, 3);
    //    Node reverseList = reverseLinkedList.ReverseList(insertAtFront.head);
    //}   
    //}
    #endregion
    #region reverse linked list wrt a specific pos from left-right
    class ReverseLinkedList
    {
        class Node
        {
            public int data;
            public Node next;
            public Node(int data, Node next=null)
            {
                this.data = data;
                this.next = next;
            }
        }

        Node ReverseList(Node head, int left, int right)
        {
            if (head == null || left == right)
                return head;

            // Create dummy node
            Node dummyNode = new Node(0);
            dummyNode.next=head;

            // Step 1: reach node just before left
            Node leftPrev = dummyNode;
            for (int i = 1; i < left; i++ )
            {
                leftPrev=leftPrev.next;
            }

            // Step 2: reverse sublist
            Node current = leftPrev.next;
            Node prev = null;


            for(int i=0;i< right-left+1;i++)
            {
                Node nextTemp=current.next;
                current.next=prev;
                prev=current;
                current=nextTemp;
            }

            // Step 3: reconnect parts
            leftPrev.next.next=current;
            leftPrev.next = prev;

            return dummyNode.next;
        }
        public static void Main(string[] args)
        {
            //1-->2-->3-->4-->5 build the list
            Node head = new Node(1, new Node(2,
                                     new Node(3, new Node(4, new Node(5)))));
            ReverseLinkedList reverseLinkedList = new ReverseLinkedList();
        Node reverseNode =    reverseLinkedList.ReverseList(head, 3, 4);
        }
    }
    #endregion
}
