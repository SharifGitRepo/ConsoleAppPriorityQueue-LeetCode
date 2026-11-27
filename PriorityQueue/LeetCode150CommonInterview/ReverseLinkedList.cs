using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class ReverseLinkedList
    {
        class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int val)
            {
                this.val = val;
                this.next = null;
            }
        }

        /*  ListNode next = current.next;  // Save path
            current.next = prev;           // Reverse arrow
            prev = current;                // Move prev
            current = next;                // Move forward
         */

        static ListNode RevList(ListNode head)
        {
            ListNode current = head;
            ListNode prev = null;

            while (current != null)
            {
                ListNode next = current.next;
                current.next = prev; // Reverse arrow
                prev = current;
                current = next;
            }
            return prev;
        }
        public static void Main(string[] args)
        {
            ListNode node1 = new ListNode(1);
            ListNode node2 = new ListNode(2);
            ListNode node3 = new ListNode(3);
            ListNode node4 = new ListNode(4);


            node1.next = node2;
            node2.next = node3;
            node3.next = node4;
            node4.next = null;

            RevList(node1);
        }
        //Dry run
        //      prev     curr      next
        //      null     1          2       
         // prev = 1 -> null

         //     1        2          3
         // prev = 2 ->1->null
         //    2         3         4
         // prev = 3 ->2->1->null
         //   3        4          null
         // prev = 4 ->3->2->1->null
         //  4        null

        //so final result prev= 4->3->2->1-null
    }
}
