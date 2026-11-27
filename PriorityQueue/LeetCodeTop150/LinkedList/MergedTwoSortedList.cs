using System;

namespace PriorityQueue.LinkedList
{
    internal class MergedTwoSortedList
    {
        #region complecated non industry standard
        //class Node
        //{
        //    public int data;
        //    public Node next;
        //    public Node(int data, Node next = null)
        //    {
        //        this.data = data;
        //        this.next = next;
        //    }
        //}

        //class SingleLinkedList
        //{
        //    public Node head;

        //    public void InsertAtEnd(int data)
        //    {
        //        Node newNode = new Node(data);

        //        if (head == null)
        //        {
        //            head = newNode;
        //            return;
        //        }

        //        Node current = head;
        //        while (current.next != null)
        //        {
        //            current = current.next;
        //        }
        //        current.next = newNode;
        //    }

        //    public Node MergeTwoSortedLists(SingleLinkedList list1, SingleLinkedList list2)
        //    {
        //        Node dummyNode = new Node(0);
        //        Node tail = dummyNode;

        //        while (list1.head != null && list2.head != null)
        //        {
        //            if (list1.head.data < list2.head.data)
        //            {
        //                tail.next = list1.head;
        //                list1.head = list1.head.next;
        //            }
        //            else
        //            {
        //                tail.next = list2.head;
        //                list2.head = list2.head.next;
        //            }

        //            tail = tail.next;
        //        }

        //        if (list1.head != null)
        //            tail.next = list1.head;
        //        else
        //            tail.next = list2.head;

        //        return dummyNode.next;
        //    }

        //    public void PrintList(Node head)
        //    {
        //        Node current = head;
        //        while (current != null)
        //        {
        //            Console.Write(current.data + " ");
        //            current = current.next;
        //        }
        //        Console.WriteLine();
        //    }
        //}

        //public static void Main(string[] args)
        //{
        //    SingleLinkedList list1 = new SingleLinkedList();
        //    list1.InsertAtEnd(1);
        //    list1.InsertAtEnd(3);
        //    list1.InsertAtEnd(5);

        //    SingleLinkedList list2 = new SingleLinkedList();
        //    list2.InsertAtEnd(1);
        //    list2.InsertAtEnd(2);
        //    list2.InsertAtEnd(4);

        //    SingleLinkedList helper = new SingleLinkedList();

        //    Node mergedHead = helper.MergeTwoSortedLists(list1, list2);

        //    helper.PrintList(mergedHead);
        //}
        #endregion

        //21. Merge Two Sorted Lists
        /*
            You are given the heads of two sorted linked lists list1 and list2.

            Merge the two lists into one sorted list. The list should be made by splicing together the nodes of the first two lists.

            Return the head of the merged linked list.

        List1: 1->2->4
        List2: 1->3->4
        Expected output: 1->1->2->3->4->4
          
         */

        #region clean follow industry standard
        public class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int val, ListNode next=null)
            {
                this.val = val;
                this.next = next;
            }
        }
        public class MergedSortedList
        {
            public ListNode MergeTwoList(ListNode list1, ListNode list2)
            {
                ListNode dummy = new ListNode(0);
                ListNode tail = dummy;

                while(list1!=null && list2!=null)
                {
                    if(list1.val < list2.val)
                    {
                        tail.next=list1;
                        list1=list1.next;
                    }
                    else
                    {
                        tail.next=list2;
                        list2=list2.next;
                    }
                    tail = tail.next;
                }
                tail.next = (list1 != null) ? list1 : list2;
                return dummy.next;
            }
        }
        public static void Main(string[] args)
        {
            //List1: 1-->3-->5
            ListNode list1 = new ListNode(1, new ListNode(3, new ListNode(5)));
            //List2: 1 --> 2 -->4
            ListNode list2 = new ListNode(1, new ListNode(2, new ListNode(4)));
            MergedSortedList mergedSortedList = new MergedSortedList();
            ListNode merged = mergedSortedList.MergeTwoList(list1, list2);
        }
        #endregion
    }
}
