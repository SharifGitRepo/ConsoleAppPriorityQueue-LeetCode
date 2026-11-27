using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LinkedList
{
    class RemoveDuplicateNodesFromList
    {
        public class ListNode
        {
            public int data;
            public ListNode next;
            public ListNode(int data, ListNode next=null)
            {
                this.data = data;
                this.next = next;
            }
        }
            static ListNode RemoveDuplicate(ListNode head)
            {
            if (head == null || head.next == null)
                return head;

            ListNode dummy = new ListNode(0, head);
            ListNode prev = dummy;
            ListNode curr = head;
                while(curr != null)
                {
                    int duplicateValue=0;
                if (curr.next !=null && curr.data == curr.next.data)
                {
                    duplicateValue = curr.data;

                    while (curr!=null && curr.data == duplicateValue)
                    {
                        curr = curr.next;
                    }
                    prev.next = curr;
                }
                else
                {
                    prev = curr;
                    curr = curr.next;
                }
               }
               return dummy.next;
            }
        public static void Main(string[] args)
        {
            ListNode listNode = new ListNode(1, new ListNode(2, new ListNode(3, new ListNode(3, new ListNode(4, new ListNode(4, new ListNode(5)))))));
            ListNode removeDuplicateFromList = RemoveDuplicate(listNode);
        }
        //}
    }
}
