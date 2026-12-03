using System;
using HomeFitPlanner.Core.DataStructures.Arrays;

namespace HomeFitPlanner.Core.DataStructures.Trees;

/// <summary>
/// Hand-written Binary Search Tree implemented using an Array representation
/// where left child = 2*i + 1 and right child = 2*i + 2.
/// Supports both iterative and recursive search, insert, traversals, and range queries.
/// </summary>
public class ArrayBinarySearchTree<TKey, TValue> where TKey : IComparable<TKey>
{
    private TKey[] _keys;
    private TValue[] _values;
    private bool[] _occupied;
    private int _count;

    public ArrayBinarySearchTree(int initialCapacity = 64)
    {
        if (initialCapacity < 16) initialCapacity = 16;
        _keys = new TKey[initialCapacity];
        _values = new TValue[initialCapacity];
        _occupied = new bool[initialCapacity];
        _count = 0;
    }

    public int Count => _count;
    public int ArrayCapacity => _keys.Length;

    public void Insert(TKey key, TValue value)
    {
        int idx = 0;
        while (true)
        {
            EnsureCapacity(idx + 1);
            if (!_occupied[idx])
            {
                _keys[idx] = key;
                _values[idx] = value;
                _occupied[idx] = true;
                _count++;
                return;
            }

            int cmp = key.CompareTo(_keys[idx]);
            idx = cmp < 0 ? (2 * idx + 1) : (2 * idx + 2);
        }
    }

    /// <summary>Recursive search returning all values matching key.</summary>
    public CustomArray<TValue> Search(TKey key)
    {
        var results = new CustomArray<TValue>();
        SearchRec(0, key, results);
        return results;
    }

    private void SearchRec(int idx, TKey key, CustomArray<TValue> results)
    {
        if (idx >= _occupied.Length || !_occupied[idx]) return;

        int cmp = key.CompareTo(_keys[idx]);
        if (cmp == 0) results.Add(_values[idx]);
        if (cmp <= 0) SearchRec(2 * idx + 1, key, results);
        if (cmp >= 0) SearchRec(2 * idx + 2, key, results);
    }

    /// <summary>Iterative binary search in the array-backed BST.</summary>
    public bool SearchIterative(TKey key, out TValue value)
    {
        int idx = 0;
        while (idx < _occupied.Length && _occupied[idx])
        {
            int cmp = key.CompareTo(_keys[idx]);
            if (cmp == 0)
            {
                value = _values[idx];
                return true;
            }
            idx = cmp < 0 ? (2 * idx + 1) : (2 * idx + 2);
        }

        value = default!;
        return false;
    }

    public CustomArray<TValue> InOrderTraversal()
    {
        var list = new CustomArray<TValue>();
        InOrderRec(0, list);
        return list;
    }

    private void InOrderRec(int idx, CustomArray<TValue> list)
    {
        if (idx >= _occupied.Length || !_occupied[idx]) return;
        InOrderRec(2 * idx + 1, list);
        list.Add(_values[idx]);
        InOrderRec(2 * idx + 2, list);
    }

    public CustomArray<TValue> GetRange(TKey minKey, TKey maxKey)
    {
        var list = new CustomArray<TValue>();
        RangeRec(0, minKey, maxKey, list);
        return list;
    }

    private void RangeRec(int idx, TKey minKey, TKey maxKey, CustomArray<TValue> list)
    {
        if (idx >= _occupied.Length || !_occupied[idx]) return;

        if (_keys[idx].CompareTo(minKey) > 0)
            RangeRec(2 * idx + 1, minKey, maxKey, list);

        if (_keys[idx].CompareTo(minKey) >= 0 && _keys[idx].CompareTo(maxKey) <= 0)
            list.Add(_values[idx]);

        if (_keys[idx].CompareTo(maxKey) < 0)
            RangeRec(2 * idx + 2, minKey, maxKey, list);
    }

    public int GetHeight() => GetHeightRec(0);

    private int GetHeightRec(int idx)
    {
        if (idx >= _occupied.Length || !_occupied[idx]) return 0;
        int left = GetHeightRec(2 * idx + 1);
        int right = GetHeightRec(2 * idx + 2);
        return 1 + (left > right ? left : right);
    }

    public void Clear()
    {
        Array.Clear(_occupied, 0, _occupied.Length);
        Array.Clear(_keys, 0, _keys.Length);
        Array.Clear(_values, 0, _values.Length);
        _count = 0;
    }

    private void EnsureCapacity(int minSize)
    {
        if (minSize <= _keys.Length) return;
        int newSize = _keys.Length;
        while (newSize < minSize) newSize *= 2;

        Array.Resize(ref _keys, newSize);
        Array.Resize(ref _values, newSize);
        Array.Resize(ref _occupied, newSize);
    }
}
