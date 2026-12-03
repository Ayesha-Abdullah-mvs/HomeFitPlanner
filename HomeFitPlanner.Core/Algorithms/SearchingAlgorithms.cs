using System;
using System.Collections.Generic;
using HomeFitPlanner.Core.DataStructures.LinkedLists;
using HomeFitPlanner.Core.DataStructures.Trees;

namespace HomeFitPlanner.Core.Algorithms;

public class SearchMetrics
{
    public int FoundIndex { get; set; } = -1;
    public long Comparisons { get; set; }
    public double ElapsedMicroseconds { get; set; }
}

/// <summary>
/// Hand-written iterative and recursive searching algorithms across Arrays, Linked Lists, and Trees,
/// plus the Select algorithm (QuickSelect Kth Smallest / Kth Largest & Median-of-Medians).
/// </summary>
public static class SearchingAlgorithms
{
    // ─── Array Linear & Binary Search (Iterative + Recursive) ────────────────

    public static SearchMetrics LinearSearch<T>(T[] array, T key, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SearchMetrics();

        for (int i = 0; i < array.Length; i++)
        {
            metrics.Comparisons++;
            if (comparer.Compare(array[i], key) == 0)
            {
                metrics.FoundIndex = i;
                return metrics;
            }
        }

        return metrics;
    }

    public static SearchMetrics LinearSearchRecursive<T>(T[] array, T key, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SearchMetrics();
        metrics.FoundIndex = LinearSearchRecInternal(array, key, 0, comparer, metrics);
        return metrics;
    }

    private static int LinearSearchRecInternal<T>(T[] array, T key, int index, IComparer<T> comparer, SearchMetrics metrics)
    {
        if (index >= array.Length) return -1;
        metrics.Comparisons++;
        if (comparer.Compare(array[index], key) == 0) return index;
        return LinearSearchRecInternal(array, key, index + 1, comparer, metrics);
    }

    public static SearchMetrics BinarySearch<T>(T[] array, T key, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SearchMetrics();

        int low = 0;
        int high = array.Length - 1;

        while (low <= high)
        {
            metrics.Comparisons++;
            int mid = low + (high - low) / 2;
            int cmp = comparer.Compare(array[mid], key);

            if (cmp == 0)
            {
                metrics.FoundIndex = mid;
                return metrics;
            }
            if (cmp < 0) low = mid + 1;
            else high = mid - 1;
        }

        return metrics;
    }

    public static SearchMetrics BinarySearchRecursive<T>(T[] array, T key, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SearchMetrics();
        metrics.FoundIndex = BinarySearchRecInternal(array, key, 0, array.Length - 1, comparer, metrics);
        return metrics;
    }

    private static int BinarySearchRecInternal<T>(T[] array, T key, int low, int high, IComparer<T> comparer, SearchMetrics metrics)
    {
        if (low > high) return -1;
        metrics.Comparisons++;
        int mid = low + (high - low) / 2;
        int cmp = comparer.Compare(array[mid], key);

        if (cmp == 0) return mid;
        if (cmp < 0) return BinarySearchRecInternal(array, key, mid + 1, high, comparer, metrics);
        return BinarySearchRecInternal(array, key, low, mid - 1, comparer, metrics);
    }

    // ─── Linked List Search (Linear & Binary, Iterative + Recursive) ──────────

    public static SearchMetrics LinearSearchLinkedListIterative<T>(SinglyLinkedList<T> list, T key, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SearchMetrics();
        var current = list.Head;
        int idx = 0;

        while (current != null)
        {
            metrics.Comparisons++;
            if (comparer.Compare(current.Value, key) == 0)
            {
                metrics.FoundIndex = idx;
                return metrics;
            }
            current = current.Next;
            idx++;
        }

        return metrics;
    }

    public static SearchMetrics LinearSearchLinkedListRecursive<T>(SinglyLinkedList<T> list, T key, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SearchMetrics();
        metrics.FoundIndex = LinearSearchListRecInternal(list.Head, key, 0, comparer, metrics);
        return metrics;
    }

    private static int LinearSearchListRecInternal<T>(SinglyNode<T>? node, T key, int idx, IComparer<T> comparer, SearchMetrics metrics)
    {
        if (node == null) return -1;
        metrics.Comparisons++;
        if (comparer.Compare(node.Value, key) == 0) return idx;
        return LinearSearchListRecInternal(node.Next, key, idx + 1, comparer, metrics);
    }

    public static SearchMetrics BinarySearchLinkedListIterative<T>(SinglyLinkedList<T> sortedList, T key, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SearchMetrics();

        SinglyNode<T>? start = sortedList.Head;
        SinglyNode<T>? end = null;
        int baseIndex = 0;

        while (start != end)
        {
            var (mid, midOffset) = FindMiddleNode(start, end);
            if (mid == null) break;

            metrics.Comparisons++;
            int cmp = comparer.Compare(mid.Value, key);
            if (cmp == 0)
            {
                metrics.FoundIndex = baseIndex + midOffset;
                return metrics;
            }
            if (cmp < 0)
            {
                baseIndex += midOffset + 1;
                start = mid.Next;
            }
            else
            {
                end = mid;
            }
        }

        return metrics;
    }

    public static SearchMetrics BinarySearchLinkedListRecursive<T>(SinglyLinkedList<T> sortedList, T key, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SearchMetrics();
        metrics.FoundIndex = BinarySearchListRecInternal(sortedList.Head, null, 0, key, comparer, metrics);
        return metrics;
    }

    private static int BinarySearchListRecInternal<T>(SinglyNode<T>? start, SinglyNode<T>? end, int baseIndex, T key, IComparer<T> comparer, SearchMetrics metrics)
    {
        if (start == end) return -1;
        var (mid, midOffset) = FindMiddleNode(start, end);
        if (mid == null) return -1;

        metrics.Comparisons++;
        int cmp = comparer.Compare(mid.Value, key);
        if (cmp == 0) return baseIndex + midOffset;
        if (cmp < 0) return BinarySearchListRecInternal(mid.Next, end, baseIndex + midOffset + 1, key, comparer, metrics);
        return BinarySearchListRecInternal(start, mid, baseIndex, key, comparer, metrics);
    }

    private static (SinglyNode<T>? Mid, int Offset) FindMiddleNode<T>(SinglyNode<T>? start, SinglyNode<T>? end)
    {
        if (start == null || start == end) return (null, 0);
        var slow = start;
        var fast = start.Next;
        int offset = 0;
        while (fast != end)
        {
            fast = fast?.Next;
            if (fast != end)
            {
                slow = slow!.Next;
                offset++;
                fast = fast?.Next;
            }
        }
        return (slow, offset);
    }

    // ─── Tree Search (Iterative + Recursive) ─────────────────────────────────

    public static bool TreeSearchIterative<TKey, TValue>(BinarySearchTree<TKey, TValue> bst, TKey key, out TValue value)
        where TKey : IComparable<TKey> => bst.SearchIterative(key, out value);

    public static bool TreeSearchRecursive<TKey, TValue>(BinarySearchTree<TKey, TValue> bst, TKey key, out TValue value)
        where TKey : IComparable<TKey>
    {
        var matches = bst.Search(key);
        if (matches.Count > 0)
        {
            value = matches[0];
            return true;
        }
        value = default!;
        return false;
    }

    // ─── Select Algorithm (Kth Smallest, Kth Largest & Median-of-Medians) ────

    /// <summary>
    /// QuickSelect: Finds the Kth smallest element (1-based: k = 1 is minimum) in O(N) average time.
    /// Does not mutate the input array.
    /// </summary>
    public static T QuickSelectKthSmallest<T>(T[] array, int k, IComparer<T>? comparer = null)
    {
        if (array == null || array.Length == 0) throw new ArgumentException("Array cannot be empty.", nameof(array));
        if (k < 1 || k > array.Length) throw new ArgumentOutOfRangeException(nameof(k));
        comparer ??= Comparer<T>.Default;

        var copy = (T[])array.Clone();
        return QuickSelectInternal(copy, 0, copy.Length - 1, k - 1, comparer);
    }

    /// <summary>
    /// QuickSelect: Finds the Kth largest element (1-based: k = 1 is maximum) in O(N) average time.
    /// </summary>
    public static T QuickSelectKthLargest<T>(T[] array, int k, IComparer<T>? comparer = null)
    {
        if (array == null || array.Length == 0) throw new ArgumentException("Array cannot be empty.", nameof(array));
        if (k < 1 || k > array.Length) throw new ArgumentOutOfRangeException(nameof(k));
        return QuickSelectKthSmallest(array, array.Length - k + 1, comparer);
    }

    /// <summary>
    /// Deterministic O(N) worst-case Blum-Floyd-Pratt-Rivest-Tarjan (Median-of-Medians) Select.
    /// </summary>
    public static T MedianOfMediansSelect<T>(T[] array, int k, IComparer<T>? comparer = null)
    {
        if (array == null || array.Length == 0) throw new ArgumentException("Array cannot be empty.", nameof(array));
        if (k < 1 || k > array.Length) throw new ArgumentOutOfRangeException(nameof(k));
        comparer ??= Comparer<T>.Default;

        var copy = (T[])array.Clone();
        return BfprtInternal(copy, 0, copy.Length - 1, k - 1, comparer);
    }

    private static T QuickSelectInternal<T>(T[] arr, int left, int right, int targetIdx, IComparer<T> comparer)
    {
        while (left <= right)
        {
            if (left == right) return arr[left];
            int pivotIdx = Partition(arr, left, right, (left + right) / 2, comparer);
            if (targetIdx == pivotIdx) return arr[pivotIdx];
            if (targetIdx < pivotIdx) right = pivotIdx - 1;
            else left = pivotIdx + 1;
        }
        return arr[targetIdx];
    }

    private static T BfprtInternal<T>(T[] arr, int left, int right, int targetIdx, IComparer<T> comparer)
    {
        if (right - left + 1 <= 5)
        {
            InsertionSortRange(arr, left, right, comparer);
            return arr[targetIdx];
        }

        int numMedians = 0;
        for (int i = left; i <= right; i += 5)
        {
            int subRight = Math.Min(i + 4, right);
            InsertionSortRange(arr, i, subRight, comparer);
            int medianIdx = i + (subRight - i) / 2;
            Swap(arr, left + numMedians, medianIdx);
            numMedians++;
        }

        T pivotVal = BfprtInternal(arr, left, left + numMedians - 1, left + numMedians / 2, comparer);
        int pivotIdx = PartitionByValue(arr, left, right, pivotVal, comparer);

        if (targetIdx == pivotIdx) return arr[pivotIdx];
        if (targetIdx < pivotIdx) return BfprtInternal(arr, left, pivotIdx - 1, targetIdx, comparer);
        return BfprtInternal(arr, pivotIdx + 1, right, targetIdx, comparer);
    }

    private static int Partition<T>(T[] arr, int left, int right, int pivotIdx, IComparer<T> comparer)
    {
        T pivot = arr[pivotIdx];
        Swap(arr, pivotIdx, right);
        int storeIdx = left;
        for (int i = left; i < right; i++)
        {
            if (comparer.Compare(arr[i], pivot) < 0)
            {
                Swap(arr, storeIdx, i);
                storeIdx++;
            }
        }
        Swap(arr, storeIdx, right);
        return storeIdx;
    }

    private static int PartitionByValue<T>(T[] arr, int left, int right, T pivotVal, IComparer<T> comparer)
    {
        int pivotIdx = left;
        for (int i = left; i <= right; i++)
        {
            if (comparer.Compare(arr[i], pivotVal) == 0)
            {
                pivotIdx = i;
                break;
            }
        }
        return Partition(arr, left, right, pivotIdx, comparer);
    }

    private static void InsertionSortRange<T>(T[] arr, int left, int right, IComparer<T> comparer)
    {
        for (int i = left + 1; i <= right; i++)
        {
            T key = arr[i];
            int j = i - 1;
            while (j >= left && comparer.Compare(arr[j], key) > 0)
            {
                arr[j + 1] = arr[j];
                j--;
            }
            arr[j + 1] = key;
        }
    }

    private static void Swap<T>(T[] arr, int a, int b)
    {
        T tmp = arr[a];
        arr[a] = arr[b];
        arr[b] = tmp;
    }
}
