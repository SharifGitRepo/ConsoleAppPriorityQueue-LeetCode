using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.Divide___Conquer
{
    public class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int val =0, ListNode next = null)
        {
            this.val = val;
            this.next = next;
        }
    }
    internal class SortList_1
    {
        static ListNode SortList(ListNode head)
        {
            if(head == null || head.next == null)
              return head; //base case

            //Step1: Split into two halves
            ListNode mid = GetMid(head);
            ListNode left = head;
            ListNode right = mid.next;
            mid.next = null; //break the link


            left = SortList(left);
            right = SortList(right);
            return MergeList(left, right);

        }

        private static ListNode GetMid(ListNode head)
        {
            ListNode slow = head;
            ListNode fast = head.next;
            while(fast != null && fast.next != null)
            {
                slow = slow.next;
                fast = fast.next.next;
            }
            return slow;
        }

        private static ListNode MergeList(ListNode list1, ListNode list2)
        {
            ListNode dummy = new ListNode(0);
            ListNode current = dummy;

            while(list1 != null && list2 != null)
            {
                if(list1.val <= list2.val)
                {
                    current.next=list1;
                    list1=list1.next;
                }
                else
                {
                    current.next=list2;
                    list2=list2.next;
                }

                current=current.next;
            }

            if(list1 != null)
            {
                current.next=list1;
            }
            else
            {
                current.next=list2;
            }
            return dummy.next;
        }

        public static void Main(string[] args)
        {
            ListNode node1 = new ListNode(4);
            ListNode node2 = new ListNode(2);
            ListNode node3 = new ListNode(1);
            ListNode node4 = new ListNode(3);

            node1.next = node2;
            node2.next = node3;
            node3.next = node4;
            

          ListNode sorted =  SortList(node1);

            // Print the sorted list
            ListNode curr = sorted;
            while (curr != null)
            {
                Console.Write(curr.val);
                if (curr.next != null) Console.Write(" → ");
                curr = curr.next;
            }
        }
    }
}
