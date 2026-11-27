using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ExceptionServices;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    internal class DelectCycle
    {
        #region detect cycle in a list old complecated approach
        //public class Node
        //{
        //    public int data;
        //    public Node next;
        //    public Node(int data, Node next=null)
        //    {
        //        this.data = data;
        //        this.next = next;
        //    }
        //}

        //public static bool DelectCycleFromLinkedList(Node head)
        //{
        //    Node slow = head;
        //    Node fast= head;
        //    while(fast!=null && fast.next != null)
        //    {
        //        slow = slow.next;
        //        fast = fast.next.next;
        //        if (slow == fast)
        //        {
        //            return true;
        //        }
        //    }
        //    return false;
        //}
        //class SingleLinkedList      
        //{
        //    public Node head;
        //}
        //static void InsertNode(SingleLinkedList singleLinkedList, int data)
        //{
        //    Node new_node = new Node(data);
        //    new_node.next = singleLinkedList.head;
        //    singleLinkedList.head=new_node;
        //}
        //public static void Main(string[] args)
        //{
        //    SingleLinkedList   singleLinkedList = new SingleLinkedList();
        //    InsertNode(singleLinkedList, 1);
        //    InsertNode(singleLinkedList, 2);
        //    InsertNode(singleLinkedList, 3);
        //    InsertNode(singleLinkedList, 4);
        //    InsertNode(singleLinkedList, 5);
        //    InsertNode(singleLinkedList, 3);
        //    InsertNode(singleLinkedList, 4);
        //    InsertNode(singleLinkedList, 5);

        //    //Node head = new Node(1);
        //    //head.next = new Node(2);
        //    //head.next.next = new Node(3);
        //    //head.next.next.next = new Node(4);
        //    //head.next.next.next.next=new Node(5);
        //    //head.next.next.next.next.next = head.next.next;
            
        //    bool result=  DelectCycleFromLinkedList(singleLinkedList.head);
        //}

        #endregion

        #region detect cycle in a list clean industry/leetcode style approach
        public class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int val)
            {
                this.val = val;
                this.next = null;
            }
        }

        public bool DetectCycle(ListNode head)
        {
            ListNode slow = head;
            ListNode fast = head;
            while (fast!=null && fast.next!=null)
            {
                slow = slow.next;
                fast = fast.next.next;
                if(slow==fast)
                {
                    return true;
                }
            }
            return false;
        }

        public static void Main(string[] args)
        {
            ListNode node1= new ListNode(1);
            ListNode node2= new ListNode(2);
            ListNode node3= new ListNode(3);
            ListNode node4= new ListNode(4);
            //1-->2-->3-->4--> points back to 2

            node1.next = node2;
            node2.next = node3;
            node3.next = node4;
            node4.next = node2;   
            
            DelectCycle cycle = new DelectCycle();
            bool result = cycle.DetectCycle(node1);
        }
        #endregion
    }
}
