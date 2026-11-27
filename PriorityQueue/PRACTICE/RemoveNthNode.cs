using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    class ListNode
    {
        public int val;
        public ListNode next;
        public ListNode(int x, ListNode next =null) {
            val = x;
            next = null;
        }
    }

    internal class RemoveNthNode
    {
        public ListNode ListNodeAtTheRight(ListNode head, int n)
        {
            ListNode dummy = new ListNode(0, head);
            ListNode slow = dummy;
            ListNode fast = dummy;
        }
       
    }
}
