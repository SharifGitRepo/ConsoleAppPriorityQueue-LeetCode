using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    internal class AddTwoNumbersUsingLinkedList
    {
        class ListNode
        {
            public int data;
            public ListNode next;
            public ListNode(int data, ListNode next=null)
            {
                this.data = data;
                this.next = next;
            }
        }
         
        static ListNode AddTwoNumbersUsingList(ListNode l1, ListNode l2)
        {
            ListNode dummy = new ListNode(0);
            ListNode current = dummy;
            int carry = 0;

            while(l1!=null || l2!=null || carry >0)
            {
                int sum = carry;
                if (l1 != null)
                {
                    sum = sum + l1.data;
                    l1 = l1.next;
                }

                if(l2!=null)
                {
                    sum = sum + l2.data;
                    l2 = l2.next;
                }

                carry=sum/10;
                current.next = new ListNode(sum % 10);
                current=current.next;
            }
            return dummy.next;
        }

        public static void Main(string[] args)
        {
            ListNode listNode1 = new ListNode(2, new ListNode(4, new ListNode(3)));
            ListNode listNode2 = new ListNode(5, new ListNode(6, new ListNode(4)));

            ListNode listNode = AddTwoNumbersUsingList(listNode1, listNode2);
        }
    }
}
