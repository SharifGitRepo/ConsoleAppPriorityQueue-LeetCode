using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PriorityQueue.Graph
{
    class AdjacencyList
    {
        class Edge
        {
            public int src;
            public int dest;
            public int weight;
            public Edge(int src, int dest, int w)
            {
                this.src = src;
                this.dest = dest;
                this.weight = w;
            }
        }
        static void CreateGraph(List<Edge>[] graph)
        {
            for (int i = 0; i < graph.Length; i++)
            {
                graph[i] = new List<Edge>();
            }
            graph[0].Add(new Edge(  0, 2,2));

            graph[1].Add(new Edge(1, 2,10));
            graph[1].Add(new Edge(1, 3,0));

            graph[2].Add(new Edge(2, 0,2));
            graph[2].Add(new Edge(2, 1,10));
            graph[2].Add(new Edge(2, 3,-1));

            graph[3].Add(new Edge(3, 1,0));
            graph[3].Add(new Edge(3, 2,-1));
        }


        public static void Main(string[] args)
        {
            int v = 4;
            List<Edge>[] Graph = new List<Edge>[v];
            CreateGraph(Graph);

            //print 2's neighbours
            for(int i = 0;i< Graph[2].Count; i++)
            {
                Edge e = Graph[2][i];
                Console.WriteLine(e.dest+ " "+ e.weight);
            }
            Console.ReadLine();
        }
    }
}
