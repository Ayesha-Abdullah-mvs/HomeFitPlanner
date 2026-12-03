using System;
using System.Collections.Generic;
using HomeFitPlanner.Core.DataStructures.Arrays;
using HomeFitPlanner.Core.DataStructures.Graphs;
using HomeFitPlanner.Core.DataStructures.Matrices;
using HomeFitPlanner.Core.DataStructures.Queues;
using HomeFitPlanner.Core.DataStructures.Stacks;

namespace HomeFitPlanner.Core.Algorithms;

public class MstEdge<T>
{
    public T From { get; set; }
    public T To { get; set; }
    public double Weight { get; set; }
    public string Label { get; set; } = string.Empty;

    public MstEdge(T from, T to, double weight, string label = "")
    {
        From = from;
        To = to;
        Weight = weight;
        Label = label;
    }
}

public class MstResult<T>
{
    public CustomArray<MstEdge<T>> Edges { get; set; } = new();
    public double TotalWeight { get; set; }
    public string AlgorithmName { get; set; } = string.Empty;
}

/// <summary>
/// Hand-written graph algorithms:
/// - BFS, DFS, Connected Components
/// - Topological Order (Kahn's & DFS)
/// - Strongly Connected Components (Kosaraju's algorithm)
/// - Minimum Spanning Tree (Prim's & Kruskal's with Union-Find)
/// - Shortest Path algorithms (Dijkstra, Bellman-Ford, Floyd-Warshall)
/// </summary>
public static class GraphAlgorithms
{
    public static CustomArray<T> BreadthFirstSearch<T>(Graph<T> graph, T start, Func<T, bool>? filter = null, int maxDepth = 4) where T : notnull
    {
        var visited = new CustomArray<T>();
        var result = new CustomArray<T>();
        var queue = new CustomQueue<T>();
        var depthQueue = new CustomQueue<int>();

        int startIdx = graph.IndexOfVertex(start);
        if (startIdx < 0) return result;

        queue.Enqueue(start);
        depthQueue.Enqueue(0);
        visited.Add(start);

        while (!queue.IsEmpty)
        {
            var current = queue.Dequeue();
            int currentDepth = depthQueue.Dequeue();

            if (currentDepth > 0) // Exclude start node itself from substitutes list
            {
                if (filter == null || filter(current))
                {
                    result.Add(current);
                }
            }

            if (currentDepth < maxDepth)
            {
                var edges = graph.GetEdges(current);
                for (int i = 0; i < edges.Count; i++)
                {
                    var neighbor = edges[i].Target;
                    if (!visited.Contains(neighbor))
                    {
                        visited.Add(neighbor);
                        queue.Enqueue(neighbor);
                        depthQueue.Enqueue(currentDepth + 1);
                    }
                }
            }
        }

        return result;
    }

    public static CustomArray<T> DepthFirstSearch<T>(Graph<T> graph, T start) where T : notnull
    {
        var visited = new CustomArray<T>();
        DfsRecursive(graph, start, visited);
        return visited;
    }

    private static void DfsRecursive<T>(Graph<T> graph, T current, CustomArray<T> visited) where T : notnull
    {
        visited.Add(current);
        var edges = graph.GetEdges(current);
        for (int i = 0; i < edges.Count; i++)
        {
            var neighbor = edges[i].Target;
            if (!visited.Contains(neighbor))
            {
                DfsRecursive(graph, neighbor, visited);
            }
        }
    }

    public static DijkstraResult<T> Dijkstra<T>(Graph<T> graph, T source, T destination) where T : notnull
    {
        var result = new DijkstraResult<T>(source, destination);

        var allVertices = graph.GetAllVertices();
        int n = allVertices.Count;
        int srcIdx = graph.IndexOfVertex(source);
        int destIdx = graph.IndexOfVertex(destination);

        if (srcIdx < 0 || destIdx < 0) return result;

        var dist = new double[n];
        var prev = new int[n];
        var visited = new bool[n];

        for (int i = 0; i < n; i++)
        {
            dist[i] = double.PositiveInfinity;
            prev[i] = -1;
            visited[i] = false;
        }

        dist[srcIdx] = 0;

        // Using hand-written PriorityQueue
        var pq = new PriorityQueue<int>();
        // PriorityQueue is Max-heap, so we enqueue negative distance to extract smallest
        pq.Enqueue(srcIdx, 0);

        while (!pq.IsEmpty)
        {
            int u = pq.Dequeue();
            if (visited[u]) continue;
            visited[u] = true;

            if (u == destIdx) break; // Reached target

            var edges = graph.GetEdgesByIndex(u);
            for (int i = 0; i < edges.Count; i++)
            {
                var edge = edges[i];
                int v = graph.IndexOfVertex(edge.Target);
                if (v < 0 || visited[v]) continue;

                double alt = dist[u] + edge.Weight;
                if (alt < dist[v])
                {
                    dist[v] = alt;
                    prev[v] = u;
                    pq.Enqueue(v, -alt);
                }
            }
        }

        if (dist[destIdx] < double.PositiveInfinity)
        {
            result.IsReachable = true;
            result.TotalDistance = dist[destIdx];

            // Reconstruct path
            var pathIndices = new CustomArray<int>();
            int curr = destIdx;
            while (curr != -1)
            {
                pathIndices.Add(curr);
                curr = prev[curr];
            }

            // Reverse path to be from source to destination
            for (int i = pathIndices.Count - 1; i >= 0; i--)
            {
                result.Path.Add(allVertices[pathIndices[i]]);
            }

            // Build human-readable step explanations
            for (int i = 0; i < result.Path.Count - 1; i++)
            {
                var from = result.Path[i];
                var to = result.Path[i + 1];
                var edges = graph.GetEdges(from);
                string label = "Advance";
                for (int e = 0; e < edges.Count; e++)
                {
                    if (EqualityComparer<T>.Default.Equals(edges[e].Target, to))
                    {
                        label = string.IsNullOrEmpty(edges[e].Label) ? "Next Progression Step" : edges[e].Label;
                        break;
                    }
                }
                result.StepDescriptions.Add($"Step {i + 1}: From {from} -> {to} ({label})");
            }
        }

        return result;
    }

    public static CustomArray<CustomArray<T>> FindConnectedComponents<T>(Graph<T> graph) where T : notnull
    {
        var components = new CustomArray<CustomArray<T>>();
        var globalVisited = new CustomArray<T>();
        var allVertices = graph.GetAllVertices();

        for (int i = 0; i < allVertices.Count; i++)
        {
            var v = allVertices[i];
            if (!globalVisited.Contains(v))
            {
                var component = DepthFirstSearch(graph, v);
                components.Add(component);
                for (int j = 0; j < component.Count; j++)
                {
                    if (!globalVisited.Contains(component[j]))
                    {
                        globalVisited.Add(component[j]);
                    }
                }
            }
        }

        return components;
    }

    // ─── Topological Sort (Kahn's Algorithm on Directed Acyclic Graph) ───────

    public static (CustomArray<T> Order, bool HasCycle) TopologicalSort<T>(Graph<T> directedGraph) where T : notnull
    {
        var allVertices = directedGraph.GetAllVertices();
        int n = allVertices.Count;
        var inDegree = new int[n];
        var order = new CustomArray<T>(n);

        for (int u = 0; u < n; u++)
        {
            var edges = directedGraph.GetEdgesByIndex(u);
            for (int e = 0; e < edges.Count; e++)
            {
                int v = directedGraph.IndexOfVertex(edges[e].Target);
                if (v >= 0) inDegree[v]++;
            }
        }

        var queue = new CustomQueue<int>();
        for (int i = 0; i < n; i++)
        {
            if (inDegree[i] == 0) queue.Enqueue(i);
        }

        while (!queue.IsEmpty)
        {
            int u = queue.Dequeue();
            order.Add(allVertices[u]);

            var edges = directedGraph.GetEdgesByIndex(u);
            for (int e = 0; e < edges.Count; e++)
            {
                int v = directedGraph.IndexOfVertex(edges[e].Target);
                if (v >= 0)
                {
                    inDegree[v]--;
                    if (inDegree[v] == 0) queue.Enqueue(v);
                }
            }
        }

        return (order, order.Count != n);
    }

    // ─── Strongly Connected Components (Kosaraju's Two-Pass DFS) ────────────

    public static CustomArray<CustomArray<T>> FindStronglyConnectedComponents<T>(Graph<T> directedGraph) where T : notnull
    {
        var allVertices = directedGraph.GetAllVertices();
        int n = allVertices.Count;
        var visited = new bool[n];
        var finishStack = new CustomStack<int>();

        for (int i = 0; i < n; i++)
        {
            if (!visited[i])
            {
                SccPass1Dfs(directedGraph, i, visited, finishStack);
            }
        }

        var transpose = directedGraph.CreateTranspose();
        Array.Fill(visited, false);
        var sccs = new CustomArray<CustomArray<T>>();

        while (!finishStack.IsEmpty)
        {
            int u = finishStack.Pop();
            if (!visited[u])
            {
                var comp = new CustomArray<T>();
                SccPass2Dfs(transpose, allVertices, u, visited, comp);
                sccs.Add(comp);
            }
        }

        return sccs;
    }

    private static void SccPass1Dfs<T>(Graph<T> g, int u, bool[] visited, CustomStack<int> finishStack) where T : notnull
    {
        visited[u] = true;
        var edges = g.GetEdgesByIndex(u);
        for (int i = 0; i < edges.Count; i++)
        {
            int v = g.IndexOfVertex(edges[i].Target);
            if (v >= 0 && !visited[v]) SccPass1Dfs(g, v, visited, finishStack);
        }
        finishStack.Push(u);
    }

    private static void SccPass2Dfs<T>(Graph<T> transpose, CustomArray<T> allVertices, int u, bool[] visited, CustomArray<T> comp) where T : notnull
    {
        visited[u] = true;
        comp.Add(allVertices[u]);
        var edges = transpose.GetEdges(allVertices[u]);
        for (int i = 0; i < edges.Count; i++)
        {
            int v = IndexOfInArray(allVertices, edges[i].Target);
            if (v >= 0 && !visited[v]) SccPass2Dfs(transpose, allVertices, v, visited, comp);
        }
    }

    private static int IndexOfInArray<T>(CustomArray<T> arr, T item)
    {
        var cmp = EqualityComparer<T>.Default;
        for (int i = 0; i < arr.Count; i++)
        {
            if (cmp.Equals(arr[i], item)) return i;
        }
        return -1;
    }

    // ─── Minimum Spanning Tree: Kruskal's & Prim's ───────────────────────────

    public static MstResult<T> MinimumSpanningTreeKruskal<T>(Graph<T> graph) where T : notnull
    {
        var result = new MstResult<T> { AlgorithmName = "Kruskal's MST" };
        var vertices = graph.GetAllVertices();
        int n = vertices.Count;
        if (n == 0) return result;

        var candidateEdges = new CustomArray<(int U, int V, double Weight, string Label)>();
        for (int u = 0; u < n; u++)
        {
            var edges = graph.GetEdgesByIndex(u);
            for (int e = 0; e < edges.Count; e++)
            {
                int v = graph.IndexOfVertex(edges[e].Target);
                if (v > u)
                {
                    candidateEdges.Add((u, v, edges[e].Weight, edges[e].Label));
                }
            }
        }

        var edgeArr = candidateEdges.ToArray();
        SortingAlgorithms.QuickSort(edgeArr, Comparer<(int U, int V, double Weight, string Label)>.Create(
            (a, b) => a.Weight.CompareTo(b.Weight)));

        int[] parent = new int[n];
        int[] rank = new int[n];
        for (int i = 0; i < n; i++) parent[i] = i;

        int Find(int x)
        {
            while (parent[x] != x)
            {
                parent[x] = parent[parent[x]];
                x = parent[x];
            }
            return x;
        }

        for (int i = 0; i < edgeArr.Length; i++)
        {
            var e = edgeArr[i];
            int ru = Find(e.U);
            int rv = Find(e.V);
            if (ru != rv)
            {
                if (rank[ru] < rank[rv]) parent[ru] = rv;
                else if (rank[ru] > rank[rv]) parent[rv] = ru;
                else { parent[rv] = ru; rank[ru]++; }

                result.Edges.Add(new MstEdge<T>(vertices[e.U], vertices[e.V], e.Weight, e.Label));
                result.TotalWeight += e.Weight;
            }
        }

        return result;
    }

    public static MstResult<T> MinimumSpanningTreePrim<T>(Graph<T> graph, T? startVertex = default) where T : notnull
    {
        var result = new MstResult<T> { AlgorithmName = "Prim's MST" };
        var vertices = graph.GetAllVertices();
        int n = vertices.Count;
        if (n == 0) return result;

        int startIdx = startVertex != null && !EqualityComparer<T>.Default.Equals(startVertex, default!)
            ? Math.Max(0, graph.IndexOfVertex(startVertex))
            : 0;

        var inMst = new bool[n];
        var pq = new PriorityQueue<(int From, int To, double Weight, string Label)>();

        void AddEdges(int u)
        {
            inMst[u] = true;
            var edges = graph.GetEdgesByIndex(u);
            for (int i = 0; i < edges.Count; i++)
            {
                int v = graph.IndexOfVertex(edges[i].Target);
                if (v >= 0 && !inMst[v])
                {
                    pq.Enqueue((u, v, edges[i].Weight, edges[i].Label), -edges[i].Weight);
                }
            }
        }

        AddEdges(startIdx);
        while (!pq.IsEmpty)
        {
            var best = pq.Dequeue();
            if (inMst[best.To]) continue;

            result.Edges.Add(new MstEdge<T>(vertices[best.From], vertices[best.To], best.Weight, best.Label));
            result.TotalWeight += best.Weight;
            AddEdges(best.To);
        }

        return result;
    }

    // ─── Additional Shortest Path Algorithms: Bellman-Ford & Floyd-Warshall ──

    public static DijkstraResult<T> BellmanFord<T>(Graph<T> graph, T source, T destination) where T : notnull
    {
        var result = new DijkstraResult<T>(source, destination);
        var vertices = graph.GetAllVertices();
        int n = vertices.Count;
        int srcIdx = graph.IndexOfVertex(source);
        int destIdx = graph.IndexOfVertex(destination);
        if (srcIdx < 0 || destIdx < 0) return result;

        var dist = new double[n];
        var prev = new int[n];
        for (int i = 0; i < n; i++)
        {
            dist[i] = double.PositiveInfinity;
            prev[i] = -1;
        }
        dist[srcIdx] = 0;

        for (int iter = 0; iter < n - 1; iter++)
        {
            bool updated = false;
            for (int u = 0; u < n; u++)
            {
                if (double.IsPositiveInfinity(dist[u])) continue;
                var edges = graph.GetEdgesByIndex(u);
                for (int e = 0; e < edges.Count; e++)
                {
                    int v = graph.IndexOfVertex(edges[e].Target);
                    if (v >= 0 && dist[u] + edges[e].Weight < dist[v])
                    {
                        dist[v] = dist[u] + edges[e].Weight;
                        prev[v] = u;
                        updated = true;
                    }
                }
            }
            if (!updated) break;
        }

        if (!double.IsPositiveInfinity(dist[destIdx]))
        {
            result.IsReachable = true;
            result.TotalDistance = dist[destIdx];
            var rev = new CustomArray<T>();
            int curr = destIdx;
            while (curr != -1)
            {
                rev.Add(vertices[curr]);
                curr = prev[curr];
            }
            for (int i = rev.Count - 1; i >= 0; i--) result.Path.Add(rev[i]);
            for (int i = 0; i < result.Path.Count - 1; i++)
            {
                result.StepDescriptions.Add($"Bellman-Ford Step {i + 1}: {result.Path[i]} -> {result.Path[i + 1]}");
            }
        }

        return result;
    }

    public static CustomMatrix FloydWarshall<T>(Graph<T> graph) where T : notnull
    {
        int n = Math.Max(1, graph.VertexCount);
        var dist = new CustomMatrix(n, n);
        const double Inf = 1e9;

        for (int i = 0; i < n; i++)
        {
            for (int j = 0; j < n; j++)
                dist[i, j] = i == j ? 0 : Inf;

            var edges = graph.GetEdgesByIndex(i);
            for (int e = 0; e < edges.Count; e++)
            {
                int j = graph.IndexOfVertex(edges[e].Target);
                if (j >= 0 && edges[e].Weight < dist[i, j])
                    dist[i, j] = edges[e].Weight;
            }
        }

        for (int k = 0; k < n; k++)
        {
            for (int i = 0; i < n; i++)
            {
                for (int j = 0; j < n; j++)
                {
                    if (dist[i, k] + dist[k, j] < dist[i, j])
                        dist[i, j] = dist[i, k] + dist[k, j];
                }
            }
        }

        return dist;
    }
}

