using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Graph
{
    class AllPathFronSourceToTarget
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
            for (int i = 0; i < graph.Length; i++)
            {
                graph[i] = new List<Edge>();
            }
            graph[0].Add(new Edge(0, 1));
            graph[0].Add(new Edge(0, 2));

            graph[1].Add(new Edge(1, 0));
            graph[1].Add(new Edge(1, 3));

            graph[2].Add(new Edge(2, 0));
            graph[2].Add(new Edge(2, 4));

            graph[3].Add(new Edge(3, 1));
            graph[3].Add(new Edge(3, 4));
            graph[3].Add(new Edge(3, 5));

            graph[4].Add(new Edge(4, 2));
            graph[4].Add(new Edge(4, 3));
            graph[4].Add(new Edge(4, 5));

            graph[5].Add(new Edge(5, 3));
            graph[5].Add(new Edge(5, 4));
            graph[5].Add(new Edge(5, 6));

            graph[6].Add(new Edge(6, 5));
        }

        static void DFS(List<Edge>[] graph, int curr, bool[] vis)
        {
            Console.Write(curr + " ");
            vis[curr] = true;
            for (int i = 0; i < graph[curr].Count; i++)
            {
                Edge e = graph[curr][i];
                if (vis[e.dest] == false)
                {
                    DFS(graph, e.dest, vis);
                }
            }
        }

        static void AllPathFromSrcToDest(List<Edge>[] graph, bool[] vis, int curr, string path, int target)
        {
            if (curr == target)
            {
                    Console.WriteLine(path + " ->");
                    return;
            }

            for(int i = 0; i < graph[curr].Count;i++)
            {
                Edge e = graph[curr][i];
                if (!vis[e.dest]) { 
                    vis[curr] = true;
                    AllPathFromSrcToDest(graph, vis, e.dest, path + e.dest, target);
                    vis[curr] = false;
                }
            }
        }
        public static void Main(string[] args)
        {
            int V = 7;
            List<Edge>[] Graph = new List<Edge>[V];
            CreateGraph(Graph);

            for (int i = 0; i < Graph[3].Count; i++)
            {
                Edge e = Graph[3][i];
                Console.WriteLine(e.dest);
            }
            bool[] vis = new bool[V];

            //for (int i = 0; i < V; i++)
            //{
            //    if (vis[i] == false)
            //    {
            //        DFS(Graph, i, vis);
            //    }
            //}
            string path = "";
            int curr = 0;
                AllPathFromSrcToDest(Graph, vis, curr, "0", 5);
            Console.ReadLine();
        }
    }
}
