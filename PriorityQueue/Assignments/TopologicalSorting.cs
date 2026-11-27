using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Assignments
{
    internal class TopologicalSorting1
    {
        class Edge
        {
            public int src;
            public int dest;
            public Edge(int s, int d)
            {
                this.src = s;
                this.dest = d;
            }
        }
        static void CreateGraph(List<Edge>[] graph)
        {
            for(int i=0;i<graph.Length;i++)
            {
                graph[i] = new List<Edge>();
            }
            //graph[0].Add(new Edge(0, 0));
            graph[4].Add(new Edge(4, 0));
            graph[4].Add(new Edge(4, 1));

            graph[5].Add(new Edge(5, 0));
            graph[5].Add(new Edge(5, 2));

            graph[2].Add(new Edge(2, 3));

            graph[3].Add(new Edge(3, 1));
        }

        static void TopologicalSorting(List<Edge>[] graph, bool[] vis, int curr, Stack<int> stack)
        {
            vis[curr] = true;
            for(int i=0;i< graph[curr].Count; i++)
            {
                Edge e = graph[curr][i];
                if (!vis[e.dest])
                {
                    TopologicalSorting(graph, vis, e.dest, stack);
                }
            }
          stack.Push(curr);
        }
        public static void Main(string[] args)
        {
            int V = 6;
            List<Edge>[] Graph = new List<Edge>[V];
            CreateGraph(Graph);

            Stack<int> stack = new Stack<int>();
            bool[] vis = new bool[V];
            for(int i=0;i<V;i++)
            {
                if (vis[i] == false)
                {
                        TopologicalSorting(Graph, vis, i, stack);
                }
            }
            for(int i = 0; i < V; i++)
            {
                Console.Write(stack.Pop());
            }
            Console.ReadLine();
        }
    }
}
