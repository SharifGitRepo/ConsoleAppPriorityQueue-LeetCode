using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    internal class RemoveNthNodeFromEndOfList
    {
        class ListNode
        {
            public int data;
            public ListNode next;
            public ListNode(int data, ListNode next = null)
            {
                this.data = data;
                this.next = next;
            }
        }

        static ListNode RemoveAtTheEndOfList(ListNode head, int n)
        {
             //if(head == null || head.next == null)
             //{
             //   return head;
             //}

             ListNode dummy = new ListNode(0,head);
             ListNode fast = dummy;
             ListNode slow = dummy;
             
             //move the fast pointer n+1 steps ahead
             for(int i=0;i<=n;i++)
             {
                fast = fast.next;
             }

             //move both pointer untill fast ponter reaches the end
             while(fast!=null)
             {
                 fast=fast.next;
                 slow = slow.next;
             }

            // slow is before the node to remove
            slow.next = slow.next.next;

            return dummy.next;
        }

        public static void Main(string[] args)
        {
            ListNode listNode = new ListNode(1, new ListNode(2, new ListNode(3, new ListNode(4, new ListNode(5)))));
            ListNode newListNode = RemoveAtTheEndOfList(listNode, 2);
        }
    }
}
