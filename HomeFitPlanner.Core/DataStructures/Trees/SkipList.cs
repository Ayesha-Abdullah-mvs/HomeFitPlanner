using System;
using HomeFitPlanner.Core.DataStructures.Arrays;

namespace HomeFitPlanner.Core.DataStructures.Trees;

/// <summary>
/// Hand-written Probabilistic Skip List providing O(log N) expected search, insertion,
/// deletion, and range queries via multi-level express forward lanes.
/// Applied in HomeFit Planner to index exercises and plans by duration/difficulty/score.
/// </summary>
public class SkipList<TKey, TValue> where TKey : IComparable<TKey>
{
    private class SkipNode
    {
        public TKey Key;
        public TValue Value;
        public SkipNode?[] Forward;

        public SkipNode(TKey key, TValue value, int level)
        {
            Key = key;
            Value = value;
            Forward = new SkipNode?[level + 1];
        }
    }

    private const int MaxLevel = 16;
    private const double Probability = 0.5;
    private readonly Random _rng;
    private readonly SkipNode _header;
    private int _currentMaxLevel;

    public int Count { get; private set; }
    public int HighestLevel => _currentMaxLevel + 1;

    public SkipList(int seed = 42)
    {
        _rng = new Random(seed);
        _header = new SkipNode(default!, default!, MaxLevel);
        _currentMaxLevel = 0;
        Count = 0;
    }

    private int RandomLevel()
    {
        int lvl = 0;
        while (_rng.NextDouble() < Probability && lvl < MaxLevel)
        {
            lvl++;
        }
        return lvl;
    }

    public void Insert(TKey key, TValue value)
    {
        var update = new SkipNode?[MaxLevel + 1];
        var current = _header;

        for (int i = _currentMaxLevel; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i]!.Key.CompareTo(key) < 0)
            {
                current = current.Forward[i]!;
            }
            update[i] = current;
        }

        int newLevel = RandomLevel();
        if (newLevel > _currentMaxLevel)
        {
            for (int i = _currentMaxLevel + 1; i <= newLevel; i++)
            {
                update[i] = _header;
            }
            _currentMaxLevel = newLevel;
        }

        var newNode = new SkipNode(key, value, newLevel);
        for (int i = 0; i <= newLevel; i++)
        {
            newNode.Forward[i] = update[i]!.Forward[i];
            update[i]!.Forward[i] = newNode;
        }

        Count++;
    }

    public bool TrySearch(TKey key, out TValue value, out int stepsVisited)
    {
        stepsVisited = 0;
        var current = _header;

        for (int i = _currentMaxLevel; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i]!.Key.CompareTo(key) < 0)
            {
                current = current.Forward[i]!;
                stepsVisited++;
            }
        }

        current = current.Forward[0];
        stepsVisited++;
        if (current != null && current.Key.CompareTo(key) == 0)
        {
            value = current.Value;
            return true;
        }

        value = default!;
        return false;
    }

    public CustomArray<TValue> SearchAll(TKey key)
    {
        var results = new CustomArray<TValue>();
        var current = _header;
        for (int i = _currentMaxLevel; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i]!.Key.CompareTo(key) < 0)
            {
                current = current.Forward[i]!;
            }
        }
        current = current.Forward[0];
        while (current != null && current.Key.CompareTo(key) == 0)
        {
            results.Add(current.Value);
            current = current.Forward[0];
        }
        return results;
    }

    public CustomArray<TValue> GetRange(TKey minKey, TKey maxKey)
    {
        var results = new CustomArray<TValue>();
        var current = _header;
        for (int i = _currentMaxLevel; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i]!.Key.CompareTo(minKey) < 0)
            {
                current = current.Forward[i]!;
            }
        }
        current = current.Forward[0];
        while (current != null && current.Key.CompareTo(maxKey) <= 0)
        {
            results.Add(current.Value);
            current = current.Forward[0];
        }
        return results;
    }

    public bool Delete(TKey key, Func<TValue, bool>? predicate = null)
    {
        var update = new SkipNode?[MaxLevel + 1];
        var current = _header;

        for (int i = _currentMaxLevel; i >= 0; i--)
        {
            while (current.Forward[i] != null && current.Forward[i]!.Key.CompareTo(key) < 0)
            {
                current = current.Forward[i]!;
            }
            update[i] = current;
        }

        current = current.Forward[0];
        while (current != null && current.Key.CompareTo(key) == 0 && predicate != null && !predicate(current.Value))
        {
            for (int i = 0; i <= _currentMaxLevel; i++)
            {
                if (update[i]!.Forward[i] == current)
                    update[i] = current;
            }
            current = current.Forward[0];
        }

        if (current == null || current.Key.CompareTo(key) != 0)
            return false;

        for (int i = 0; i <= _currentMaxLevel; i++)
        {
            if (update[i]!.Forward[i] != current) break;
            update[i]!.Forward[i] = current.Forward[i];
        }

        while (_currentMaxLevel > 0 && _header.Forward[_currentMaxLevel] == null)
        {
            _currentMaxLevel--;
        }

        Count--;
        return true;
    }

    public CustomArray<TValue> ToArray()
    {
        var result = new CustomArray<TValue>(Count);
        var current = _header.Forward[0];
        while (current != null)
        {
            result.Add(current.Value);
            current = current.Forward[0];
        }
        return result;
    }

    public void Clear()
    {
        for (int i = 0; i <= MaxLevel; i++) _header.Forward[i] = null;
        _currentMaxLevel = 0;
        Count = 0;
    }
}
