using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop150.LinkedList
{
    public class LRUCache
    {
        private readonly int _capacity;
        private readonly Dictionary<int, LinkedListNode<(int Key, int Value)>> _map;
        private readonly LinkedList<(int Key, int Value)> _list;

        public LRUCache(int capacity)
        {
            _capacity = capacity;
            _map = new Dictionary<int, LinkedListNode<(int Key, int Value)>>();
            _list = new LinkedList<(int Key, int Value)>();
        }

        public int Get(int key)
        {
            if (!_map.TryGetValue(key, out var node))
                return -1;

            // Move accessed node to front (most recently used)
            _list.Remove(node);
            _list.AddFirst(node);
            return node.Value.Value;
        }

        public void Put(int key, int value)
        {
            if (_map.TryGetValue(key, out var existingNode))
            {
                // Update value and move to front
                _list.Remove(existingNode);
                var newNode = new LinkedListNode<(int Key, int Value)>((key, value));
                _list.AddFirst(newNode);
                _map[key] = newNode;
                return;
            }

            // If at capacity, evict LRU (last node)
            if (_list.Count == _capacity)
            {
                var lruNode = _list.Last!;
                _list.RemoveLast();
                _map.Remove(lruNode.Value.Key);
            }

            // Insert new node at front
            var nodeToAdd = new LinkedListNode<(int Key, int Value)>((key, value));
            _list.AddFirst(nodeToAdd);
            _map.Add(key, nodeToAdd);
        }

       //  ==============================================

            //private class Node
            //{
            //    public int Key;
            //    public int Value;
            //    public Node Prev;
            //    public Node Next;
            //    public Node(int key, int value)
            //    {
            //        Key = key;
            //        Value = value;
            //    }
            //}

            //private readonly int _capacity;
            //private readonly Dictionary<int, Node> _map;
            //private readonly Node _head; // dummy head (most recently used side)
            //private readonly Node _tail; // dummy tail (least recently used side)

            //public LRUCache(int capacity)
            //{
            //    _capacity = capacity;
            //    _map = new Dictionary<int, Node>();
            //    _head = new Node(0, 0);
            //    _tail = new Node(0, 0);
            //    _head.Next = _tail;
            //    _tail.Prev = _head;
            //}

            //public int Get(int key)
            //{
            //    if (!_map.TryGetValue(key, out var node))
            //    {
            //        return -1;
            //    }
            //    MoveToFront(node);
            //    return node.Value;
            //}

            //public void Put(int key, int value)
            //{
            //    if (_map.TryGetValue(key, out var existing))
            //    {
            //        existing.Value = value;
            //        MoveToFront(existing);
            //        return;
            //    }

            //    if (_map.Count == _capacity)
            //    {
            //        var lru = _tail.Prev;
            //        Remove(lru);
            //        _map.Remove(lru.Key);
            //    }

            //    var node = new Node(key, value);
            //    _map[key] = node;
            //    AddToFront(node);
            //}

            //private void Remove(Node node)
            //{
            //    node.Prev.Next = node.Next;
            //    node.Next.Prev = node.Prev;
            //}

            //private void AddToFront(Node node)
            //{
            //    node.Next = _head.Next;
            //    node.Prev = _head;
            //    _head.Next.Prev = node;
            //    _head.Next = node;
            //}

            //private void MoveToFront(Node node)
            //{
            //    Remove(node);
            //    AddToFront(node);
            //}


        public static void Main(string[] args)
        {
            // Example usage matching LeetCode-style test
            LRUCache cache = new LRUCache(2 /* capacity */);

            cache.Put(1, 1);   // cache: {1=1}
            cache.Put(2, 2);   // cache: {1=1, 2=2}
            Console.WriteLine(cache.Get(1));      // returns 1, cache becomes {2=2, 1=1}
            cache.Put(3, 3);    // evicts key 2, cache: {1=1, 3=3}
            Console.WriteLine(cache.Get(2));      // returns -1 (not found)
            cache.Put(4, 4);    // evicts key 1, cache: {3=3, 4=4}
            Console.WriteLine(cache.Get(1));      // returns -1 (not found)
            Console.WriteLine(cache.Get(3));      // returns 3
            Console.WriteLine(cache.Get(4));      // returns 4

            // Keep console open if running outside an IDE
            Console.ReadLine();
        }
    }
}
