using System;
using System.Collections.Generic;
using System.ComponentModel.Design;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Graph
{
    internal class DetectCycleInGraph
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
            graph[0].Add(new Edge(0, 4));

            graph[1].Add(new Edge(1, 0));
            //graph[1].Add(new Edge(1, 4));
            graph[1].Add(new Edge(1, 2));

            graph[2].Add(new Edge(2, 1));
            graph[2].Add(new Edge(2, 3));

            graph[3].Add(new Edge(3, 2));

            graph[4].Add(new Edge(4, 0));
            //graph[4].Add(new Edge(4, 1));
            graph[4].Add(new Edge(4, 5));

            graph[5].Add(new Edge(5, 4));
        }
            static bool DetectCycle(List<Edge>[] graph, bool[] vis, int curr, int parent)
            {
                vis[curr] = true;

                for(int i=0;i < graph[curr].Count; i++)
                {
                    Edge e = graph[curr][i];
                    if (vis[e.dest] == true && e.dest != parent)
                    {
                        return true;
                    }
                    if (!vis[e.dest])
                    {
                        if(DetectCycle(graph, vis, e.dest, curr))
                        {
                        return true;
                        }
                    }
                }
                return false;
            }
       
        public static void Main(string[] args)
        {
            int V = 6;
            List<Edge>[] graph = new List<Edge>[V];
            bool[] vis = new bool[V];
            CreateGraph(graph);
            bool result = DetectCycle(graph, vis, 0, -1);
            Console.WriteLine(result);
            Console.ReadLine();
        }
    }
}
