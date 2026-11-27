using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCode150CommonInterview
{
    internal class MergeTwoSortedLinkedList
    {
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

        public static ListNode MergeTwoSortedLists(ListNode list1, ListNode list2)
        {
            ListNode dummy = new ListNode(0);
            ListNode current =dummy;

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

            //attach the remaining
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
            ListNode node1 = new ListNode(1);
            ListNode node2 = new ListNode(2);
            ListNode node3 = new ListNode(3);
            ListNode node4 = new ListNode(4);
            ListNode node5 = new ListNode(5);
            ListNode node6 = new ListNode(6);

            node1.next = node3;
            node3.next = node5;
            node5.next = null;

            node2.next = node4;
            node4.next = node6;
            node6.next = null;

            MergeTwoSortedLists(node1, node2);
        }
    }
    /*
     * Visual — Before the else line
        After processing 1,2,3 from list1:

        dummy → [0] → [1] → [2] → [3]
                            ↑
                         current

        list2 → [4] → [5] → [6]


    What happens when current.next = list2
    current is pointing at node [3]
    current.next = list2 means:
   → attach list2 to node [3]'s next pointer

    [3].next = [4] → [5] → [6]

    Now the chain becomes:
    [0] → [1] → [2] → [3] → [4] → [5] → [6]
     ↑                 ↑
    dummy            current
     * 
     */
}
