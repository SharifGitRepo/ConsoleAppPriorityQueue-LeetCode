using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.LeetCodeTop50.General_Graph
{
    internal class CloneGraph1
    {
        public class Node
        {
            public int val;
            public IList<Node> neighbors;

            public Node()
            {
                val = 0;
                neighbors = new List<Node>();
            }

            public Node(int _val)
            {
                val = _val;
                neighbors = new List<Node>();
            }

            public Node(int _val, List<Node> _neighbors)
            {
                val = _val;
                neighbors = _neighbors;
            }
        }

        private static Dictionary<Node, Node> visited = new Dictionary<Node, Node>();

        public static Node CloneGraph(Node node)
        {
            if (node == null)
                return null;

            //If already cloned return existing clone
            if (visited.ContainsKey(node))
                return visited[node];

            //create new clone node
            Node clone = new Node(node.val);
            visited[node] = clone;

            //Recursively clone all neighbours
            foreach (Node neighbour in node.neighbors)
            {
                clone.neighbors.Add(CloneGraph(neighbour));
            }

            return clone;
        }

        public static void Main(string[] args)
        {

            // Build graph: 1 -- 2
            //              |    |
            //              4 -- 3


            Node n1 = new Node(1);
            Node n2 = new Node(2);
            Node n3 = new Node(3);
            Node n4 = new Node(4);

            n1.neighbors.Add(n2); n1.neighbors.Add(n4);
            n2.neighbors.Add(n1); n2.neighbors.Add(n3);
            n3.neighbors.Add(n2); n3.neighbors.Add(n4);
            n4.neighbors.Add(n1); n4.neighbors.Add(n3);

            Node cloned = CloneGraph(n1);
        }
    }
}
