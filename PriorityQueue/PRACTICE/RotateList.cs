using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.PRACTICE
{
    internal class RotateList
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
        ListNode Rotate_List(ListNode head, int k)
        {
            if (head == null || head.next == null || k == 0)
                return head;

            ListNode tailNode = head;
            int length = 1;
            while(tailNode.next != null)
            {
                tailNode = tailNode.next;
                length++;
            }

            //make the list circular
            tailNode.next = head;

            int stepsToFindNewTail = length - (k % length);
            ListNode newTail = tailNode;
            while(stepsToFindNewTail-- > 0)
            {
                newTail = newTail.next;
            }
            //break the cycle
            ListNode newHead = newTail.next;
            newTail.next = null;
            return newHead;
        }
        public static void Main(string[] args)
        {
            RotateList rotateList = new RotateList();
            ListNode node1 = new ListNode(1);
            ListNode node2 = new ListNode(2);
            ListNode node3 = new ListNode(3);
            node1.next = node2;
            node2.next = node3;
            node3.next = null;
            rotateList.Rotate_List(node1, 2);
        }
    }
}
