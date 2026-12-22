using System;
using System.Collections.Generic;

namespace Gameplay
{
    public static class Route
    {
        // Breadth-first search on an unweighted graph. Each edge costs one move.
        public static int Distance(int[][] neighbors, int start, int goal)
        {
            int[] distance = new int[neighbors.Length];
            Array.Fill(distance, -1);
            distance[start] = 0;
            var queue = new Queue<int>();
            queue.Enqueue(start);
            while (queue.Count > 0)
            {
                int here = queue.Dequeue();
                if (here == goal) return distance[here];
                foreach (int next in neighbors[here])
                {
                    if (distance[next] >= 0) continue;
                    distance[next] = distance[here] + 1;
                    queue.Enqueue(next);
                }
            }
            return -1;
        }
    }
}
