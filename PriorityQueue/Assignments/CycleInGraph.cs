using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Assignments
{
    class CycleInGraph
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
        static bool DetectCycleInGraph(List<Edge>[] graph, bool[] vis, int curr, bool[] recursion)
        {
            vis[curr] = true;
            recursion[curr] = true;
            for(int i = 0; i < graph[curr].Count; i++)
            {
                Edge e = graph[curr][i];
                if (recursion[e.dest] == true)
                {
                    return true; 
                }
                else if (!vis[e.dest])
                {
                   if( DetectCycleInGraph(graph, vis, e.dest, recursion))
                    {
                        return true;
                    }
                }
            }
            recursion[curr] = false;
            return false;
        }
        static void CreateGraph(List<Edge>[] graph)
        {
            for(int i = 0; i < graph.Length; i++)
            {
                graph[i] = new List<Edge>();
            }
            graph[0].Add(new Edge(0, 2));

            graph[1].Add(new Edge(1, 0));

            graph[2].Add(new Edge(2, 3));

            //graph[3].Add(new Edge(3, 0));
        }
        public static void Main(string[] args)
        {
            int V = 4;
            bool[] vis = new bool[V];
            bool[] recur = new bool[V];
            List<Edge>[] graph = new List<Edge>[V];
            CreateGraph(graph);
            for(int i = 0; i < V; i++)
            {
                if (!vis[i])
                {
                    bool res = DetectCycleInGraph(graph, vis, 0, recur);
                    if (res)
                    {
                        Console.WriteLine(res);
                        break;
                    }
                }
            }
            Console.ReadLine();
        }
    }
}
