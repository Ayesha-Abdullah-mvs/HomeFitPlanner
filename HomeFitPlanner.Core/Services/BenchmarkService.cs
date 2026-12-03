using System;
using System.Diagnostics;
using HomeFitPlanner.Core.Algorithms;
using HomeFitPlanner.Core.DataStructures.Arrays;
using HomeFitPlanner.Core.DataStructures.HashTables;
using HomeFitPlanner.Core.DataStructures.Pointers;
using HomeFitPlanner.Core.DataStructures.Trees;

namespace HomeFitPlanner.Core.Services;

public class AlgorithmBenchmarkItem
{
    public string AlgorithmName { get; set; } = string.Empty;
    public double ElapsedMicroseconds { get; set; }
    public long OperationsCount { get; set; }
    public string TheoreticalTimeComplexity { get; set; } = string.Empty;
    public string TheoreticalSpaceComplexity { get; set; } = string.Empty;
    public string Details { get; set; } = string.Empty;
}

public class BenchmarkComparisonGroup
{
    public string CategoryName { get; set; } = string.Empty;
    public int InputSize { get; set; }
    public CustomArray<AlgorithmBenchmarkItem> Items { get; set; } = new();
}

/// <summary>
/// Powers the Screen 9 Performance Lab by executing empirical timing comparisons
/// and contrasting empirical performance with theoretical Big-O complexity.
/// </summary>
public class BenchmarkService
{
    public BenchmarkComparisonGroup RunSortingComparison(int n)
    {
        var group = new BenchmarkComparisonGroup
        {
            CategoryName = "Sorting Algorithms",
            InputSize = n
        };

        int[] original = GenerateRandomIntArray(n);

        // 1. Bubble Sort
        if (n <= 5000)
        {
            int[] arr = (int[])original.Clone();
            var sw = Stopwatch.StartNew();
            var m = SortingAlgorithms.BubbleSort(arr);
            sw.Stop();
            group.Items.Add(new AlgorithmBenchmarkItem
            {
                AlgorithmName = "Bubble Sort",
                ElapsedMicroseconds = Math.Round(sw.Elapsed.TotalMicroseconds, 1),
                OperationsCount = m.Comparisons,
                TheoreticalTimeComplexity = "O(N²)",
                TheoreticalSpaceComplexity = "O(1)",
                Details = $"{m.Comparisons:N0} comps, {m.Swaps:N0} swaps"
            });
        }
        else
        {
            group.Items.Add(new AlgorithmBenchmarkItem
            {
                AlgorithmName = "Bubble Sort",
                ElapsedMicroseconds = 0,
                OperationsCount = 0,
                TheoreticalTimeComplexity = "O(N²)",
                TheoreticalSpaceComplexity = "O(1)",
                Details = "Skipped (N too large for O(N²))"
            });
        }

        // 2. Insertion Sort
        if (n <= 5000)
        {
            int[] arr = (int[])original.Clone();
            var sw = Stopwatch.StartNew();
            var m = SortingAlgorithms.InsertionSort(arr);
            sw.Stop();
            group.Items.Add(new AlgorithmBenchmarkItem
            {
                AlgorithmName = "Insertion Sort",
                ElapsedMicroseconds = Math.Round(sw.Elapsed.TotalMicroseconds, 1),
                OperationsCount = m.Comparisons,
                TheoreticalTimeComplexity = "O(N²)",
                TheoreticalSpaceComplexity = "O(1)",
                Details = $"{m.Comparisons:N0} comps, {m.Swaps:N0} shifts"
            });
        }

        // 3. Selection Sort
        if (n <= 5000)
        {
            int[] arr = (int[])original.Clone();
            var sw = Stopwatch.StartNew();
            var m = SortingAlgorithms.SelectionSort(arr);
            sw.Stop();
            group.Items.Add(new AlgorithmBenchmarkItem
            {
                AlgorithmName = "Selection Sort",
                ElapsedMicroseconds = Math.Round(sw.Elapsed.TotalMicroseconds, 1),
                OperationsCount = m.Comparisons,
                TheoreticalTimeComplexity = "O(N²)",
                TheoreticalSpaceComplexity = "O(1)",
                Details = $"{m.Comparisons:N0} comps, {m.Swaps:N0} swaps"
            });
        }

        // 4. Merge Sort
        {
            int[] arr = (int[])original.Clone();
            var sw = Stopwatch.StartNew();
            var m = SortingAlgorithms.MergeSort(arr);
            sw.Stop();
            group.Items.Add(new AlgorithmBenchmarkItem
            {
                AlgorithmName = "Merge Sort",
                ElapsedMicroseconds = Math.Round(sw.Elapsed.TotalMicroseconds, 1),
                OperationsCount = m.Comparisons,
                TheoreticalTimeComplexity = "O(N log N)",
                TheoreticalSpaceComplexity = "O(N)",
                Details = $"{m.Comparisons:N0} comparisons"
            });
        }

        // 5. Quick Sort
        {
            int[] arr = (int[])original.Clone();
            var sw = Stopwatch.StartNew();
            var m = SortingAlgorithms.QuickSort(arr);
            sw.Stop();
            group.Items.Add(new AlgorithmBenchmarkItem
            {
                AlgorithmName = "Quick Sort",
                ElapsedMicroseconds = Math.Round(sw.Elapsed.TotalMicroseconds, 1),
                OperationsCount = m.Comparisons,
                TheoreticalTimeComplexity = "O(N log N)",
                TheoreticalSpaceComplexity = "O(log N)",
                Details = $"{m.Comparisons:N0} comparisons"
            });
        }

        // 6. Heap Sort
        {
            int[] arr = (int[])original.Clone();
            var sw = Stopwatch.StartNew();
            var m = SortingAlgorithms.HeapSort(arr);
            sw.Stop();
            group.Items.Add(new AlgorithmBenchmarkItem
            {
                AlgorithmName = "Heap Sort",
                ElapsedMicroseconds = Math.Round(sw.Elapsed.TotalMicroseconds, 1),
                OperationsCount = m.Comparisons,
                TheoreticalTimeComplexity = "O(N log N)",
                TheoreticalSpaceComplexity = "O(1)",
                Details = $"{m.Comparisons:N0} comps, {m.Swaps:N0} swaps"
            });
        }

        // 7. Counting Sort (Linear Time O(N+K))
        {
            int[] bounded = new int[n];
            for (int i = 0; i < n; i++) bounded[i] = original[i] % 1000;
            var sw = Stopwatch.StartNew();
            var m = SortingAlgorithms.CountingSort(bounded);
            sw.Stop();
            group.Items.Add(new AlgorithmBenchmarkItem
            {
                AlgorithmName = "Counting Sort",
                ElapsedMicroseconds = Math.Round(sw.Elapsed.TotalMicroseconds, 1),
                OperationsCount = m.Swaps,
                TheoreticalTimeComplexity = "O(N + K) Linear",
                TheoreticalSpaceComplexity = "O(N + K)",
                Details = $"0 comparisons! {m.Swaps:N0} bucket writes"
            });
        }

        // 8. Radix Sort (Linear Time O(d(N+10)))
        {
            int[] arr = (int[])original.Clone();
            var sw = Stopwatch.StartNew();
            var m = SortingAlgorithms.RadixSort(arr);
            sw.Stop();
            group.Items.Add(new AlgorithmBenchmarkItem
            {
                AlgorithmName = "Radix Sort (LSD)",
                ElapsedMicroseconds = Math.Round(sw.Elapsed.TotalMicroseconds, 1),
                OperationsCount = m.Swaps,
                TheoreticalTimeComplexity = "O(d(N+b)) Linear",
                TheoreticalSpaceComplexity = "O(N + b)",
                Details = $"0 comparisons! {m.Swaps:N0} digit passes"
            });
        }

        return group;
    }

    public BenchmarkComparisonGroup RunSearchComparison(int n)
    {
        var group = new BenchmarkComparisonGroup
        {
            CategoryName = "Linear vs Binary Search",
            InputSize = n
        };

        int[] array = new int[n];
        for (int i = 0; i < n; i++) array[i] = i * 2; // Sorted even numbers

        int target = (n - 1) * 2; // Target near the end (worst-case for linear)

        // Linear Search
        var sw1 = Stopwatch.StartNew();
        var m1 = SearchingAlgorithms.LinearSearch(array, target);
        sw1.Stop();
        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Linear Search",
            ElapsedMicroseconds = Math.Round(sw1.Elapsed.TotalMicroseconds, 2),
            OperationsCount = m1.Comparisons,
            TheoreticalTimeComplexity = "O(N)",
            TheoreticalSpaceComplexity = "O(1)",
            Details = $"Inspected {m1.Comparisons:N0} elements sequentially"
        });

        // Binary Search
        var sw2 = Stopwatch.StartNew();
        var m2 = SearchingAlgorithms.BinarySearch(array, target);
        sw2.Stop();
        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Binary Search",
            ElapsedMicroseconds = Math.Round(sw2.Elapsed.TotalMicroseconds, 2),
            OperationsCount = m2.Comparisons,
            TheoreticalTimeComplexity = "O(log N)",
            TheoreticalSpaceComplexity = "O(1)",
            Details = $"Inspected only {m2.Comparisons:N0} midpoints logarithmically"
        });

        return group;
    }

    public BenchmarkComparisonGroup RunTreesComparison(int n)
    {
        var group = new BenchmarkComparisonGroup
        {
            CategoryName = "Plain BST vs Self-Balancing AVL Tree",
            InputSize = n
        };

        // Insert sequential items (1 to n) which causes BST to degenerate to O(N) linked list!
        int[] sortedData = new int[n];
        for (int i = 0; i < n; i++) sortedData[i] = i + 1;

        // Plain BST
        var bst = new BinarySearchTree<int, string>();
        var swBstInsert = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
        {
            bst.Insert(sortedData[i], $"Item {sortedData[i]}");
        }
        swBstInsert.Stop();
        int bstHeight = bst.GetHeight();

        var swBstSearch = Stopwatch.StartNew();
        bst.Search(n); // search last item
        swBstSearch.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Plain BST (Unbalanced)",
            ElapsedMicroseconds = Math.Round(swBstInsert.Elapsed.TotalMicroseconds, 1),
            OperationsCount = bstHeight,
            TheoreticalTimeComplexity = "O(N) degraded",
            TheoreticalSpaceComplexity = "O(N)",
            Details = $"Tree Height: {bstHeight} (Degenerated to linked list!) | Search: {swBstSearch.Elapsed.TotalMicroseconds:F1}μs"
        });

        // AVL Tree
        var avl = new AvlTree<int, string>();
        var swAvlInsert = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
        {
            avl.Insert(sortedData[i], $"Item {sortedData[i]}");
        }
        swAvlInsert.Stop();
        int avlHeight = avl.GetHeight();

        var swAvlSearch = Stopwatch.StartNew();
        avl.Search(n);
        swAvlSearch.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "AVL Tree (Self-Balancing)",
            ElapsedMicroseconds = Math.Round(swAvlInsert.Elapsed.TotalMicroseconds, 1),
            OperationsCount = avlHeight,
            TheoreticalTimeComplexity = "O(log N)",
            TheoreticalSpaceComplexity = "O(N)",
            Details = $"Tree Height: {avlHeight} (Strictly balanced with rotations!) | Search: {swAvlSearch.Elapsed.TotalMicroseconds:F1}μs"
        });

        // Red-Black Tree
        var rb = new RedBlackTree<int, string>();
        var swRbInsert = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
        {
            rb.Insert(sortedData[i], $"Item {sortedData[i]}");
        }
        swRbInsert.Stop();
        int rbHeight = rb.GetHeight();

        var swRbSearch = Stopwatch.StartNew();
        rb.SearchIterative(n, out _);
        swRbSearch.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Red-Black Tree (Linked)",
            ElapsedMicroseconds = Math.Round(swRbInsert.Elapsed.TotalMicroseconds, 1),
            OperationsCount = rbHeight,
            TheoreticalTimeComplexity = "O(log N)",
            TheoreticalSpaceComplexity = "O(N)",
            Details = $"Tree Height: {rbHeight} (Color-balanced O(log N)) | Search: {swRbSearch.Elapsed.TotalMicroseconds:F1}μs"
        });

        // Skip List
        var skip = new SkipList<int, string>();
        var swSkipInsert = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
        {
            skip.Insert(sortedData[i], $"Item {sortedData[i]}");
        }
        swSkipInsert.Stop();

        var swSkipSearch = Stopwatch.StartNew();
        skip.TrySearch(n, out _, out int skipSteps);
        swSkipSearch.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Skip List (Probabilistic)",
            ElapsedMicroseconds = Math.Round(swSkipInsert.Elapsed.TotalMicroseconds, 1),
            OperationsCount = skip.HighestLevel,
            TheoreticalTimeComplexity = "O(log N) exp",
            TheoreticalSpaceComplexity = "O(N log N)",
            Details = $"Express Levels: {skip.HighestLevel} | Search Steps: {skipSteps} ({swSkipSearch.Elapsed.TotalMicroseconds:F1}μs)"
        });

        // Array-backed BST (capped for sequential degenerate N to avoid huge sparse allocation)
        int arrN = Math.Min(n, 16);
        var arrBst = new ArrayBinarySearchTree<int, string>(32);
        var swArrBst = Stopwatch.StartNew();
        for (int i = 0; i < arrN; i++)
        {
            // Insert median-balanced sample into ArrayBST
            int key = ((i * 7) % arrN) + 1;
            arrBst.Insert(key, $"Item {key}");
        }
        swArrBst.Stop();
        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Array-Backed BST (2i+1, 2i+2)",
            ElapsedMicroseconds = Math.Round(swArrBst.Elapsed.TotalMicroseconds, 1),
            OperationsCount = arrBst.GetHeight(),
            TheoreticalTimeComplexity = "O(log N) avg",
            TheoreticalSpaceComplexity = "O(2^h)",
            Details = $"Array Slots: {arrBst.ArrayCapacity} | Height: {arrBst.GetHeight()} (N={arrN} sample)"
        });

        return group;
    }

    public BenchmarkComparisonGroup RunHashTableComparison(int n)
    {
        var group = new BenchmarkComparisonGroup
        {
            CategoryName = "Hash Tables: Chaining vs Open Addressing",
            InputSize = n
        };

        // Separate Chaining
        var chaining = new ChainingHashTable<string, int>(n / 2);
        var swChaining = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
        {
            chaining.Insert($"exercise_key_{i}", i);
        }
        swChaining.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Separate Chaining",
            ElapsedMicroseconds = Math.Round(swChaining.Elapsed.TotalMicroseconds, 1),
            OperationsCount = chaining.TotalCollisions,
            TheoreticalTimeComplexity = "O(1) avg",
            TheoreticalSpaceComplexity = "O(N + Buckets)",
            Details = $"{chaining.TotalCollisions:N0} collisions resolved in linked buckets (Load: {chaining.LoadFactor:F2})"
        });

        // Open Addressing (Linear Probing)
        var openAddr = new OpenAddressingHashTable<string, int>(n * 2, ProbingStrategy.Linear);
        var swOpen = Stopwatch.StartNew();
        for (int i = 0; i < n; i++)
        {
            openAddr.Insert($"exercise_key_{i}", i);
        }
        swOpen.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Open Addressing (Linear Probing)",
            ElapsedMicroseconds = Math.Round(swOpen.Elapsed.TotalMicroseconds, 1),
            OperationsCount = openAddr.TotalCollisions,
            TheoreticalTimeComplexity = "O(1) avg",
            TheoreticalSpaceComplexity = "O(Capacity)",
            Details = $"{openAddr.TotalCollisions:N0} probe collisions resolved in-place (Load: {openAddr.LoadFactor:F2})"
        });

        return group;
    }

    public BenchmarkComparisonGroup RunMultiplicationComparison(int digits)
    {
        var group = new BenchmarkComparisonGroup
        {
            CategoryName = "Large Integer Multiplication",
            InputSize = digits
        };

        var rng = new Random(42);
        string num1 = GenerateLargeNumberString(digits, rng);
        string num2 = GenerateLargeNumberString(digits, rng);

        // Grade-School Multiplication O(N^2)
        var sw1 = Stopwatch.StartNew();
        string res1 = MathAlgorithms.MultiplyGradeSchool(num1, num2);
        sw1.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Grade-School Multiplication",
            ElapsedMicroseconds = Math.Round(sw1.Elapsed.TotalMicroseconds, 1),
            OperationsCount = (long)digits * digits,
            TheoreticalTimeComplexity = "O(N²)",
            TheoreticalSpaceComplexity = "O(N)",
            Details = $"{digits}x{digits} digit grid calculation"
        });

        // Karatsuba Divide-and-Conquer O(N^1.585)
        var sw2 = Stopwatch.StartNew();
        string res2 = MathAlgorithms.MultiplyKaratsuba(num1, num2);
        sw2.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "Karatsuba Divide & Conquer",
            ElapsedMicroseconds = Math.Round(sw2.Elapsed.TotalMicroseconds, 1),
            OperationsCount = (long)Math.Pow(digits, 1.585),
            TheoreticalTimeComplexity = "O(N^1.585)",
            TheoreticalSpaceComplexity = "O(N log N)",
            Details = $"3 sub-multiplications per recursion"
        });

        return group;
    }

    public BenchmarkComparisonGroup RunPointersAndSelectionComparison(int n)
    {
        var group = new BenchmarkComparisonGroup
        {
            CategoryName = "Unmanaged Pointers, Linked Lists & QuickSelect",
            InputSize = n
        };

        // 1. Unmanaged PointerArray (System Heap + Pointer Arithmetic)
        var swPtrArr = Stopwatch.StartNew();
        using var ptrArr = new PointerArray<int>(Math.Max(16, n));
        for (int i = 0; i < n; i++) ptrArr.Add(i);
        long ptrBytes = ptrArr.AllocatedBytes;
        int foundPtr = ptrArr.LinearSearchIterative(n - 1);
        swPtrArr.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "PointerArray<int> (Unmanaged Heap)",
            ElapsedMicroseconds = Math.Round(swPtrArr.Elapsed.TotalMicroseconds, 1),
            OperationsCount = ptrBytes,
            TheoreticalTimeComplexity = "O(1) index / O(N) scan",
            TheoreticalSpaceComplexity = $"{ptrBytes:N0} bytes",
            Details = $"AllocHGlobal @ 0x{ptrArr.BaseAddress:X} | Found idx={foundPtr}"
        });

        // 2. Unmanaged PointerLinkedList
        int listN = Math.Min(n, 2000);
        var swPtrList = Stopwatch.StartNew();
        using var ptrList = new PointerLinkedList();
        for (int i = 0; i < listN; i++) ptrList.AddLast(i, i * 1.5);
        long listBytes = ptrList.ActiveHeapBytes;
        ptrList.SearchIterative(listN - 1, out _);
        swPtrList.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "PointerLinkedList (Node* Heap)",
            ElapsedMicroseconds = Math.Round(swPtrList.Elapsed.TotalMicroseconds, 1),
            OperationsCount = listBytes,
            TheoreticalTimeComplexity = "O(N) traverse",
            TheoreticalSpaceComplexity = $"{listBytes:N0} bytes",
            Details = $"{ptrList.TotalAllocations:N0} manual heap node allocs"
        });

        // 3. QuickSelect (Kth Smallest / Largest) vs Full Sort
        int[] data = GenerateRandomIntArray(n);
        int k = Math.Max(1, n / 2);
        var swSelect = Stopwatch.StartNew();
        int kth = SearchingAlgorithms.QuickSelectKthSmallest(data, k);
        swSelect.Stop();

        group.Items.Add(new AlgorithmBenchmarkItem
        {
            AlgorithmName = "QuickSelect (Kth Element)",
            ElapsedMicroseconds = Math.Round(swSelect.Elapsed.TotalMicroseconds, 1),
            OperationsCount = k,
            TheoreticalTimeComplexity = "O(N) avg",
            TheoreticalSpaceComplexity = "O(1)",
            Details = $"Found k={k} smallest ({kth:N0}) without full sort"
        });

        return group;
    }

    private static int[] GenerateRandomIntArray(int size)
    {
        var rng = new Random(12345);
        var arr = new int[size];
        for (int i = 0; i < size; i++)
        {
            arr[i] = rng.Next(1, 1000000);
        }
        return arr;
    }

    private static string GenerateLargeNumberString(int digits, Random rng)
    {
        char[] chars = new char[digits];
        chars[0] = (char)('1' + rng.Next(9));
        for (int i = 1; i < digits; i++)
        {
            chars[i] = (char)('0' + rng.Next(10));
        }
        return new string(chars);
    }
}

