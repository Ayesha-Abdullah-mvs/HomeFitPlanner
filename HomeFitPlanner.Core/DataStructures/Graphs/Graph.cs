using System;
using System.Collections.Generic;
using HomeFitPlanner.Core.DataStructures.Arrays;
using HomeFitPlanner.Core.DataStructures.Matrices;

namespace HomeFitPlanner.Core.DataStructures.Graphs;

public enum GraphType
{
    UndirectedWeighted,
    DirectedWeighted,
    UndirectedUnweighted,
    DirectedUnweighted
}

public class GraphEdge<T>
{
    public T Target { get; }
    public double Weight { get; set; }
    public string Label { get; set; }

    public GraphEdge(T target, double weight, string label = "")
    {
        Target = target;
        Weight = weight;
        Label = label;
    }
}

/// <summary>
/// Hand-written generic graph structure supporting Adjacency List and Adjacency Matrix
/// representations across Directed/Undirected and Weighted/Unweighted graph types.
/// </summary>
public class Graph<T> where T : notnull
{
    private readonly CustomArray<T> _vertices = new();
    private readonly CustomArray<CustomArray<GraphEdge<T>>> _adjacencyList = new();
    private readonly IEqualityComparer<T> _comparer;

    public int VertexCount => _vertices.Count;
    public GraphType Type { get; set; } = GraphType.UndirectedWeighted;

    public Graph(IEqualityComparer<T>? comparer = null, GraphType type = GraphType.UndirectedWeighted)
    {
        _comparer = comparer ?? EqualityComparer<T>.Default;
        Type = type;
    }

    public int AddVertex(T vertex)
    {
        int existingIndex = IndexOfVertex(vertex);
        if (existingIndex >= 0) return existingIndex;

        int newIndex = _vertices.Count;
        _vertices.Add(vertex);
        _adjacencyList.Add(new CustomArray<GraphEdge<T>>());
        return newIndex;
    }

    public void AddEdge(T source, T target, double weight, bool bidirectional = true, string label = "")
    {
        int srcIdx = AddVertex(source);
        int tgtIdx = AddVertex(target);

        // Check if edge already exists
        var srcEdges = _adjacencyList[srcIdx];
        bool found = false;
        for (int i = 0; i < srcEdges.Count; i++)
        {
            if (_comparer.Equals(srcEdges[i].Target, target))
            {
                srcEdges[i].Weight = weight;
                srcEdges[i].Label = label;
                found = true;
                break;
            }
        }
        if (!found)
        {
            srcEdges.Add(new GraphEdge<T>(target, weight, label));
        }

        if (bidirectional)
        {
            var tgtEdges = _adjacencyList[tgtIdx];
            bool foundRev = false;
            for (int i = 0; i < tgtEdges.Count; i++)
            {
                if (_comparer.Equals(tgtEdges[i].Target, source))
                {
                    tgtEdges[i].Weight = weight;
                    tgtEdges[i].Label = label;
                    foundRev = true;
                    break;
                }
            }
            if (!foundRev)
            {
                tgtEdges.Add(new GraphEdge<T>(source, weight, label));
            }
        }
    }

    public int IndexOfVertex(T vertex)
    {
        for (int i = 0; i < _vertices.Count; i++)
        {
            if (_comparer.Equals(_vertices[i], vertex))
                return i;
        }
        return -1;
    }

    public T GetVertex(int index) => _vertices[index];

    public CustomArray<T> GetAllVertices() => _vertices.Clone();

    public CustomArray<GraphEdge<T>> GetEdges(T vertex)
    {
        int idx = IndexOfVertex(vertex);
        if (idx < 0) return new CustomArray<GraphEdge<T>>();
        return _adjacencyList[idx].Clone();
    }

    public CustomArray<GraphEdge<T>> GetEdgesByIndex(int index)
    {
        if (index < 0 || index >= _adjacencyList.Count)
            return new CustomArray<GraphEdge<T>>();
        return _adjacencyList[index].Clone();
    }

    public void Clear()
    {
        _vertices.Clear();
        _adjacencyList.Clear();
    }

    /// <summary>
    /// Converts the graph's Adjacency List into an N x N Adjacency Matrix representation
    /// (0 means no direct edge; positive values store edge weights).
    /// </summary>
    public CustomMatrix ToAdjacencyMatrix()
    {
        int n = Math.Max(1, _vertices.Count);
        var matrix = new CustomMatrix(n, n);
        for (int i = 0; i < _vertices.Count; i++)
        {
            var edges = _adjacencyList[i];
            for (int e = 0; e < edges.Count; e++)
            {
                int j = IndexOfVertex(edges[e].Target);
                if (j >= 0)
                {
                    matrix[i, j] = edges[e].Weight;
                }
            }
        }
        return matrix;
    }

    /// <summary>
    /// Builds the transpose graph G^T (all directed edges reversed) for Kosaraju's SCC.
    /// </summary>
    public Graph<T> CreateTranspose()
    {
        var transpose = new Graph<T>(_comparer, GraphType.DirectedWeighted);
        for (int i = 0; i < _vertices.Count; i++)
        {
            transpose.AddVertex(_vertices[i]);
        }
        for (int i = 0; i < _vertices.Count; i++)
        {
            var edges = _adjacencyList[i];
            for (int e = 0; e < edges.Count; e++)
            {
                transpose.AddEdge(edges[e].Target, _vertices[i], edges[e].Weight, bidirectional: false, label: edges[e].Label);
            }
        }
        return transpose;
    }
}

