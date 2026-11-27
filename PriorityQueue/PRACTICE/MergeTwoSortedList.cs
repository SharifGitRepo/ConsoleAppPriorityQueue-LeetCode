using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class MergeTwoSortedList
    {

        class ListNode
        {
            public int val;
            public ListNode next;
            public ListNode(int x)
            {
                val=x;
                next = null;
            }
        }
        ListNode Merte2SortedList(ListNode list1, ListNode list2)
        {
            ListNode dummy = new ListNode(0);
            ListNode tail = dummy;
            while (list1.next != null && list2.next != null)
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
            tail.next = list1 != null ? list1 : list2;
            return dummy.next;
        }
        public static void Main(string[] args)
        {
            MergeTwoSortedList mergeTwoSortedList = new MergeTwoSortedList();

            ListNode node1 = new ListNode(1);
            ListNode node2 = new ListNode(2);
            ListNode node3 = new ListNode(4);

            node1.next = node2;
            node2.next = node3;
            node3.next = null;

            ListNode node6 = new ListNode(1);
            ListNode node7 = new ListNode(3);
            ListNode node8 = new ListNode(4);
            node6.next = node7;
            node7.next = node8;
            node8.next = null;


            

            mergeTwoSortedList.Merte2SortedList(node1, node6);
        }
    }
}
