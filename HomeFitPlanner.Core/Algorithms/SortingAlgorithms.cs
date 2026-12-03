using System;
using System.Collections.Generic;
using HomeFitPlanner.Core.DataStructures.Stacks;

namespace HomeFitPlanner.Core.Algorithms;

public class SortMetrics
{
    public long Comparisons { get; set; }
    public long Swaps { get; set; }
    public double ElapsedMicroseconds { get; set; }
}

/// <summary>
/// Hand-written sorting algorithms implemented from scratch.
/// Includes iterative and recursive variants of Bubble, Insertion, Selection, Merge, Quick, Heap,
/// plus O(n) Linear-Time Sorting (Counting Sort and Radix Sort).
/// </summary>
public static class SortingAlgorithms
{
    public static SortMetrics BubbleSort<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        int n = array.Length;

        for (int i = 0; i < n - 1; i++)
        {
            bool swapped = false;
            for (int j = 0; j < n - i - 1; j++)
            {
                metrics.Comparisons++;
                if (comparer.Compare(array[j], array[j + 1]) > 0)
                {
                    Swap(array, j, j + 1);
                    metrics.Swaps++;
                    swapped = true;
                }
            }
            if (!swapped) break;
        }

        return metrics;
    }

    public static SortMetrics InsertionSort<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        int n = array.Length;

        for (int i = 1; i < n; i++)
        {
            T key = array[i];
            int j = i - 1;

            while (j >= 0)
            {
                metrics.Comparisons++;
                if (comparer.Compare(array[j], key) > 0)
                {
                    array[j + 1] = array[j];
                    metrics.Swaps++;
                    j--;
                }
                else
                {
                    break;
                }
            }
            array[j + 1] = key;
        }

        return metrics;
    }

    public static SortMetrics SelectionSort<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        int n = array.Length;

        for (int i = 0; i < n - 1; i++)
        {
            int minIdx = i;
            for (int j = i + 1; j < n; j++)
            {
                metrics.Comparisons++;
                if (comparer.Compare(array[j], array[minIdx]) < 0)
                {
                    minIdx = j;
                }
            }

            if (minIdx != i)
            {
                Swap(array, i, minIdx);
                metrics.Swaps++;
            }
        }

        return metrics;
    }

    public static SortMetrics MergeSort<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        if (array.Length <= 1) return metrics;

        var temp = new T[array.Length];
        MergeSortInternal(array, temp, 0, array.Length - 1, comparer, metrics);
        return metrics;
    }

    private static void MergeSortInternal<T>(T[] array, T[] temp, int left, int right, IComparer<T> comparer, SortMetrics metrics)
    {
        if (left >= right) return;

        int mid = left + (right - left) / 2;
        MergeSortInternal(array, temp, left, mid, comparer, metrics);
        MergeSortInternal(array, temp, mid + 1, right, comparer, metrics);
        Merge(array, temp, left, mid, right, comparer, metrics);
    }

    private static void Merge<T>(T[] array, T[] temp, int left, int mid, int right, IComparer<T> comparer, SortMetrics metrics)
    {
        for (int k = left; k <= right; k++)
        {
            temp[k] = array[k];
        }

        int i = left;
        int j = mid + 1;
        int idx = left;

        while (i <= mid && j <= right)
        {
            metrics.Comparisons++;
            if (comparer.Compare(temp[i], temp[j]) <= 0)
            {
                array[idx++] = temp[i++];
            }
            else
            {
                array[idx++] = temp[j++];
                metrics.Swaps++;
            }
        }

        while (i <= mid)
        {
            array[idx++] = temp[i++];
        }

        while (j <= right)
        {
            array[idx++] = temp[j++];
        }
    }

    public static SortMetrics QuickSort<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        if (array.Length <= 1) return metrics;

        QuickSortInternal(array, 0, array.Length - 1, comparer, metrics);
        return metrics;
    }

    private static void QuickSortInternal<T>(T[] array, int low, int high, IComparer<T> comparer, SortMetrics metrics)
    {
        if (low < high)
        {
            int p = Partition(array, low, high, comparer, metrics);
            QuickSortInternal(array, low, p - 1, comparer, metrics);
            QuickSortInternal(array, p + 1, high, comparer, metrics);
        }
    }

    private static int Partition<T>(T[] array, int low, int high, IComparer<T> comparer, SortMetrics metrics)
    {
        // Median-of-three pivot selection to prevent worst-case on sorted data
        int mid = low + (high - low) / 2;
        if (comparer.Compare(array[low], array[mid]) > 0) Swap(array, low, mid);
        if (comparer.Compare(array[low], array[high]) > 0) Swap(array, low, high);
        if (comparer.Compare(array[mid], array[high]) > 0) Swap(array, mid, high);

        Swap(array, mid, high);
        T pivot = array[high];
        int i = low - 1;

        for (int j = low; j < high; j++)
        {
            metrics.Comparisons++;
            if (comparer.Compare(array[j], pivot) <= 0)
            {
                i++;
                Swap(array, i, j);
                metrics.Swaps++;
            }
        }

        Swap(array, i + 1, high);
        metrics.Swaps++;
        return i + 1;
    }

    public static SortMetrics HeapSort<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        int n = array.Length;

        // Build max heap
        for (int i = n / 2 - 1; i >= 0; i--)
        {
            Heapify(array, n, i, comparer, metrics);
        }

        // Extract elements one by one
        for (int i = n - 1; i > 0; i--)
        {
            Swap(array, 0, i);
            metrics.Swaps++;
            Heapify(array, i, 0, comparer, metrics);
        }

        return metrics;
    }

    private static void Heapify<T>(T[] array, int n, int i, IComparer<T> comparer, SortMetrics metrics)
    {
        int largest = i;
        int left = 2 * i + 1;
        int right = 2 * i + 2;

        if (left < n)
        {
            metrics.Comparisons++;
            if (comparer.Compare(array[left], array[largest]) > 0)
            {
                largest = left;
            }
        }

        if (right < n)
        {
            metrics.Comparisons++;
            if (comparer.Compare(array[right], array[largest]) > 0)
            {
                largest = right;
            }
        }

        if (largest != i)
        {
            Swap(array, i, largest);
            metrics.Swaps++;
            Heapify(array, n, largest, comparer, metrics);
        }
    }

    private static void Swap<T>(T[] array, int a, int b)
    {
        T temp = array[a];
        array[a] = array[b];
        array[b] = temp;
    }

    // ─── Recursive Elementary & Iterative Divide-and-Conquer Variants ────────

    public static SortMetrics BubbleSortRecursive<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        if (array.Length > 1)
            BubbleSortRecInternal(array, array.Length, comparer, metrics);
        return metrics;
    }

    private static void BubbleSortRecInternal<T>(T[] array, int n, IComparer<T> comparer, SortMetrics metrics)
    {
        if (n <= 1) return;
        bool swapped = false;
        for (int i = 0; i < n - 1; i++)
        {
            metrics.Comparisons++;
            if (comparer.Compare(array[i], array[i + 1]) > 0)
            {
                Swap(array, i, i + 1);
                metrics.Swaps++;
                swapped = true;
            }
        }
        if (swapped) BubbleSortRecInternal(array, n - 1, comparer, metrics);
    }

    public static SortMetrics InsertionSortRecursive<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        if (array.Length > 1)
            InsertionSortRecInternal(array, array.Length, comparer, metrics);
        return metrics;
    }

    private static void InsertionSortRecInternal<T>(T[] array, int n, IComparer<T> comparer, SortMetrics metrics)
    {
        if (n <= 1) return;
        InsertionSortRecInternal(array, n - 1, comparer, metrics);
        T last = array[n - 1];
        int j = n - 2;
        while (j >= 0)
        {
            metrics.Comparisons++;
            if (comparer.Compare(array[j], last) > 0)
            {
                array[j + 1] = array[j];
                metrics.Swaps++;
                j--;
            }
            else break;
        }
        array[j + 1] = last;
    }

    public static SortMetrics SelectionSortRecursive<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        if (array.Length > 1)
            SelectionSortRecInternal(array, 0, comparer, metrics);
        return metrics;
    }

    private static void SelectionSortRecInternal<T>(T[] array, int start, IComparer<T> comparer, SortMetrics metrics)
    {
        if (start >= array.Length - 1) return;
        int minIdx = start;
        for (int j = start + 1; j < array.Length; j++)
        {
            metrics.Comparisons++;
            if (comparer.Compare(array[j], array[minIdx]) < 0) minIdx = j;
        }
        if (minIdx != start)
        {
            Swap(array, start, minIdx);
            metrics.Swaps++;
        }
        SelectionSortRecInternal(array, start + 1, comparer, metrics);
    }

    public static SortMetrics MergeSortIterative<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        int n = array.Length;
        if (n <= 1) return metrics;

        var temp = new T[n];
        for (int currSize = 1; currSize < n; currSize *= 2)
        {
            for (int left = 0; left < n - 1; left += 2 * currSize)
            {
                int mid = Math.Min(left + currSize - 1, n - 1);
                int right = Math.Min(left + 2 * currSize - 1, n - 1);
                if (mid < right)
                    Merge(array, temp, left, mid, right, comparer, metrics);
            }
        }
        return metrics;
    }

    public static SortMetrics QuickSortIterative<T>(T[] array, IComparer<T>? comparer = null)
    {
        comparer ??= Comparer<T>.Default;
        var metrics = new SortMetrics();
        if (array.Length <= 1) return metrics;

        var stack = new CustomStack<(int Low, int High)>();
        stack.Push((0, array.Length - 1));

        while (!stack.IsEmpty)
        {
            var (low, high) = stack.Pop();
            if (low < high)
            {
                int p = Partition(array, low, high, comparer, metrics);
                if (p - 1 > low) stack.Push((low, p - 1));
                if (p + 1 < high) stack.Push((p + 1, high));
            }
        }
        return metrics;
    }

    // ─── Linear Time O(N) Sorting: Counting Sort & Radix Sort ────────────────

    /// <summary>
    /// Counting Sort on non-negative integer keys in O(N + K) time with 0 element comparisons.
    /// Stable sort preserving relative order of equal keys.
    /// </summary>
    public static SortMetrics CountingSort(int[] array)
    {
        var metrics = new SortMetrics();
        if (array.Length <= 1) return metrics;

        int max = array[0];
        int min = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] > max) max = array[i];
            if (array[i] < min) min = array[i];
        }

        int range = max - min + 1;
        int[] count = new int[range];
        int[] output = new int[array.Length];

        for (int i = 0; i < array.Length; i++)
        {
            count[array[i] - min]++;
            metrics.Swaps++;
        }

        for (int i = 1; i < range; i++)
        {
            count[i] += count[i - 1];
        }

        for (int i = array.Length - 1; i >= 0; i--)
        {
            int idx = array[i] - min;
            output[count[idx] - 1] = array[i];
            count[idx]--;
            metrics.Swaps++;
        }

        for (int i = 0; i < array.Length; i++)
        {
            array[i] = output[i];
        }
        return metrics;
    }

    /// <summary>
    /// Stable Counting Sort on generic objects using an integer key selector.
    /// </summary>
    public static SortMetrics CountingSortByKey<T>(T[] array, Func<T, int> keySelector)
    {
        var metrics = new SortMetrics();
        if (array.Length <= 1) return metrics;

        int min = keySelector(array[0]);
        int max = min;
        for (int i = 1; i < array.Length; i++)
        {
            int k = keySelector(array[i]);
            if (k < min) min = k;
            if (k > max) max = k;
        }

        int range = max - min + 1;
        int[] count = new int[range];
        var output = new T[array.Length];

        for (int i = 0; i < array.Length; i++)
        {
            count[keySelector(array[i]) - min]++;
            metrics.Swaps++;
        }

        for (int i = 1; i < range; i++)
            count[i] += count[i - 1];

        for (int i = array.Length - 1; i >= 0; i--)
        {
            int idx = keySelector(array[i]) - min;
            output[count[idx] - 1] = array[i];
            count[idx]--;
            metrics.Swaps++;
        }

        for (int i = 0; i < array.Length; i++)
            array[i] = output[i];

        return metrics;
    }

    /// <summary>
    /// LSD Radix Sort (base 10) for non-negative integers in O(d * (N + 10)) linear time.
    /// </summary>
    public static SortMetrics RadixSort(int[] array)
    {
        var metrics = new SortMetrics();
        if (array.Length <= 1) return metrics;

        int max = array[0];
        for (int i = 1; i < array.Length; i++)
        {
            if (array[i] > max) max = array[i];
        }

        int[] output = new int[array.Length];
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            int[] count = new int[10];
            for (int i = 0; i < array.Length; i++)
            {
                int digit = Math.Abs(array[i] / exp) % 10;
                count[digit]++;
                metrics.Swaps++;
            }

            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = array.Length - 1; i >= 0; i--)
            {
                int digit = Math.Abs(array[i] / exp) % 10;
                output[count[digit] - 1] = array[i];
                count[digit]--;
                metrics.Swaps++;
            }

            for (int i = 0; i < array.Length; i++)
                array[i] = output[i];
        }

        return metrics;
    }

    /// <summary>
    /// LSD Radix Sort on generic objects using a non-negative integer key selector.
    /// </summary>
    public static SortMetrics RadixSortByKey<T>(T[] array, Func<T, int> keySelector)
    {
        var metrics = new SortMetrics();
        if (array.Length <= 1) return metrics;

        int max = Math.Max(0, keySelector(array[0]));
        for (int i = 1; i < array.Length; i++)
        {
            int k = Math.Max(0, keySelector(array[i]));
            if (k > max) max = k;
        }

        var output = new T[array.Length];
        for (int exp = 1; max / exp > 0; exp *= 10)
        {
            int[] count = new int[10];
            for (int i = 0; i < array.Length; i++)
            {
                int digit = (Math.Max(0, keySelector(array[i])) / exp) % 10;
                count[digit]++;
                metrics.Swaps++;
            }

            for (int i = 1; i < 10; i++)
                count[i] += count[i - 1];

            for (int i = array.Length - 1; i >= 0; i--)
            {
                int digit = (Math.Max(0, keySelector(array[i])) / exp) % 10;
                output[count[digit] - 1] = array[i];
                count[digit]--;
                metrics.Swaps++;
            }

            for (int i = 0; i < array.Length; i++)
                array[i] = output[i];
        }

        return metrics;
    }
}

