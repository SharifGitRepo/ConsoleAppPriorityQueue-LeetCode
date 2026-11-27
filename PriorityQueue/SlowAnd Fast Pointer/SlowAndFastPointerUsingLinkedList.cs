using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.SlowAnd_Fast_Pointer
{
    class SlowAndFastPointerUsingLinkedList
    {
        public static void Main(string[] args)
        {
            LinkedList<int> listNode = new LinkedList<int>();
            listNode.AddFirst(1);
            listNode.AddFirst(2);
            listNode.AddFirst(3);
            listNode.AddFirst(4);
            listNode.AddFirst(5);

            LinkedListNode<int> head = listNode.First; //head
           
            LinkedListNode<int> slow, fast;
            //slow = listNode.First;
            //fast = listNode.First;
            slow = head;
            fast = head;

            while(fast!=null && fast.Next != null)
            {
                slow = slow.Next;
                fast = fast.Next.Next;
            }
            int res = slow.Value;
        }
    }
}
