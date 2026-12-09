using System;
using HomeFitPlanner.Core.Algorithms;
using HomeFitPlanner.Core.DataStructures.Arrays;
using HomeFitPlanner.Core.DataStructures.Graphs;
using HomeFitPlanner.Core.DataStructures.HashTables;
using HomeFitPlanner.Core.DataStructures.Heaps;
using HomeFitPlanner.Core.DataStructures.LinkedLists;
using HomeFitPlanner.Core.DataStructures.Matrices;
using HomeFitPlanner.Core.DataStructures.Pointers;
using HomeFitPlanner.Core.DataStructures.Queues;
using HomeFitPlanner.Core.DataStructures.Stacks;
using HomeFitPlanner.Core.DataStructures.Trees;
using HomeFitPlanner.Core.Models;
using HomeFitPlanner.Core.Services;

namespace HomeFitPlanner.Tests;

public class Program
{
    private static int _passed = 0;
    private static int _failed = 0;

    public static void Main(string[] args)
    {
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        Console.WriteLine("   HomeFit Planner: Complete CSC-200 & CSC-200L Verification Test Suite        ");
        Console.WriteLine("   Institute of Data Science, UET Lahore                                        ");
        Console.WriteLine("================================================================================");
        Console.ResetColor();

        RunTest("1. Custom Dynamic Array (Doubling Strategy)", TestCustomArray);
        RunTest("2. Jagged Array (7-Day Variable Schedule Grid)", TestJaggedArray);
        RunTest("3. String Sanitizer (Manual Text Cleaning & Tokenizer)", TestStringSanitizer);
        RunTest("4. Searching Algorithms (Linear & Binary Search)", TestSearchingAlgorithms);
        RunTest("5. Sorting Algorithms (Bubble, Insertion, Selection, Merge, Quick, Heap)", TestSortingAlgorithms);
        RunTest("6. Large Integer Multiplication (Iterative, Recursive, Grade-School, Karatsuba)", TestMultiplicationAlgorithms);
        RunTest("7. Section 9 Worked Example: Plan Generation (Jagged, Heaps, Deque, PQ)", TestWorkedExamplePlanGeneration);
        RunTest("8. Section 6.6 Plan Adaptation Rules (Recursive Overload)", TestPlanAdaptation);
        RunTest("9. Singly, Doubly & Circular Linked Lists", TestAllLinkedLists);
        RunTest("10. Custom LIFO Stacks, Undo/Redo & Expression Evaluator", TestStackAndExpressions);
        RunTest("11. Queue Structures (Linear, Circular Buffer, Deque, Priority Queue)", TestQueues);
        RunTest("12. Linked BST, Array BST, AVL & Red-Black Tree", TestAllTrees);
        RunTest("13. Probabilistic Skip List & Range Queries", TestSkipList);
        RunTest("14. Hash Functions & Hash Tables (Chaining vs Open Addressing)", TestHashTablesAndFunctions);
        RunTest("15. Graph Algorithms (BFS, DFS, Topo Sort, SCC, MST, Dijkstra, Bellman-Ford)", TestGraphAlgorithms);
        RunTest("16. Prefix Tree (Trie) & User Authentication", TestAuthenticationDsa);
        RunTest("17. Unmanaged Pointers, Pointer Arithmetic & Heap Memory Management", TestPointersAndMemoryManagement);
        RunTest("18. 2D Matrix Manipulation & Weekly Muscle-Load Matrix", TestMatrixOperations);
        RunTest("19. Linear-Time O(N) Sorting (Counting, Radix) & Recursive/Iterative Variants", TestLinearAndRecursiveSorting);
        RunTest("20. Iter/Rec Search (Array, LinkedList, Tree) & Select (QuickSelect/BFPRT)", TestExtendedSearchAndSelect);
        RunTest("21. Complexity Analysis (Master Theorem, Recursion Tree & Substitution)", TestComplexityAnalysis);
        RunTest("22. Mini Excel, HTML Web Scraper & Formal Report Generator", TestMiniExcelScraperAndReport);

        Console.WriteLine();
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        if (_failed == 0)
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine($"   ALL {_passed} TEST SUITES PASSED SUCCESSFULLY! (0 Failures)");
        }
        else
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine($"   TEST RUN COMPLETED: {_passed} Passed, {_failed} FAILED");
        }
        Console.ForegroundColor = ConsoleColor.Cyan;
        Console.WriteLine("================================================================================");
        Console.ResetColor();
        Environment.ExitCode = _failed == 0 ? 0 : 1;
    }

    private static void RunSkipped(string testName)
    {
        Console.ForegroundColor = ConsoleColor.DarkGray;
        Console.Write($"Running: {testName.PadRight(65)} ");
        Console.ForegroundColor = ConsoleColor.DarkYellow;
        Console.WriteLine("[PENDING SPRINT 2]");
        Console.ResetColor();
    }

    private static void RunTest(string testName, Action testAction)
    {
        try
        {
            Console.Write($"Running: {testName.PadRight(65)} ");
            testAction();
            Console.ForegroundColor = ConsoleColor.Green;
            Console.WriteLine("[PASS]");
            Console.ResetColor();
            _passed++;
        }
        catch (Exception ex)
        {
            Console.ForegroundColor = ConsoleColor.Red;
            Console.WriteLine("[FAIL]");
            Console.WriteLine($"  Error: {ex.Message}");
            Console.ResetColor();
            _failed++;
        }
    }

    private static void AssertTrue(bool condition, string message)
    {
        if (!condition) throw new Exception($"Assertion failed: {message}");
    }

    private static void AssertEqual<T>(T expected, T actual, string message)
    {
        if (!object.Equals(expected, actual))
            throw new Exception($"Assertion failed for '{message}'. Expected: {expected}, Actual: {actual}");
    }

    private static void TestCustomArray()
    {
        var arr = new CustomArray<int>();
        for (int i = 0; i < 10; i++) arr.Add(i * 10);

        AssertEqual(10, arr.Count, "Array count after 10 adds");
        AssertEqual(0, arr[0], "First element");
        AssertEqual(90, arr[9], "Last element");

        arr.Insert(2, 999);
        AssertEqual(11, arr.Count, "Count after insert");
        AssertEqual(999, arr[2], "Inserted element at index 2");
        AssertEqual(20, arr[3], "Shifted element at index 3");

        arr.RemoveAt(2);
        AssertEqual(10, arr.Count, "Count after RemoveAt");
        AssertEqual(20, arr[2], "Element at index 2 restored");

        AssertTrue(arr.Contains(50), "Contains element 50");
        AssertTrue(!arr.Contains(999), "Does not contain removed element");
    }

    private static void TestJaggedArray()
    {
        var jagged = new JaggedArray<string>(7);
        AssertEqual(7, jagged.RowCount, "Jagged array has 7 rows for days of week");

        jagged.SetRow(0, new[] { "March in Place", "Chair Squat", "Wall Push-up", "Hamstring Stretch" });
        jagged.SetRow(1, new[] { "Rest" });

        AssertEqual(4, jagged.GetColumnCount(0), "Monday has 4 exercises");
        AssertEqual(1, jagged.GetColumnCount(1), "Tuesday has 1 entry");
        AssertEqual("Chair Squat", jagged[0, 1], "Monday 2nd exercise");
        AssertEqual("Rest", jagged[1, 0], "Tuesday rest");

        jagged.AddToRow(1, "Optional Light Walk");
        AssertEqual(2, jagged.GetColumnCount(1), "Tuesday now has 2 entries");
    }

    private static void TestStringSanitizer()
    {
        string raw = "   Wall  Push-up (Beginner)   ";
        string trimmed = StringSanitizer.ManualTrim(raw);
        AssertEqual("Wall  Push-up (Beginner)", trimmed, "Manual trim");

        string lower = StringSanitizer.ManualToLower(trimmed);
        AssertEqual("wall  push-up (beginner)", lower, "Manual to-lower");

        string cleaned = StringSanitizer.CleanAlphaNumericAndSpaces(raw);
        AssertEqual("Wall Push-up (Beginner)", cleaned, "Clean alphanumeric and normalized spaces");

        string[] tokens = StringSanitizer.ManualSplit("Chest,Arms,Core", ',');
        AssertEqual(3, tokens.Length, "Manual split count");
        AssertEqual("Chest", tokens[0], "Token 0");
        AssertEqual("Core", tokens[2], "Token 2");
    }

    private static void TestSinglyLinkedList()
    {
        var list = new SinglyLinkedList<string>();
        list.AddLast("Warm-up");
        list.AddLast("Main");
        list.AddLast("Cool-down");
        list.AddFirst("Pre-check");

        AssertEqual(4, list.Count, "Singly linked list count");
        AssertEqual("Pre-check", list.Head!.Value, "Head value");
        AssertEqual("Cool-down", list.Tail!.Value, "Tail value");

        bool removed = list.Remove("Main");
        AssertTrue(removed, "Removed middle element");
        AssertEqual(3, list.Count, "Count after remove");
    }

    private static void TestDoublyLinkedList()
    {
        var dll = new DoublyLinkedList<string>();
        var n1 = dll.AddLast("March in place");
        var n2 = dll.AddLast("Wall Push-up");
        var n3 = dll.AddLast("Plank");
        var n4 = dll.AddLast("Hamstring Stretch");

        AssertEqual(4, dll.Count, "Doubly linked list count");
        AssertEqual(n2, n1.Next, "Forward navigation");
        AssertEqual(n1, n2.Prev, "Backward navigation");

        // O(1) removal of node during workout
        dll.RemoveNode(n3);
        AssertEqual(3, dll.Count, "Count after node removal");
        AssertEqual(n4, n2.Next, "Link repaired after removal");
        AssertEqual(n2, n4.Prev, "Back-link repaired after removal");

        // In-place reversal for cool-down
        dll.Reverse();
        AssertEqual("Hamstring Stretch", dll.Head!.Value, "Reversed head");
        AssertEqual("March in place", dll.Tail!.Value, "Reversed tail");
    }

    private static void TestCircularLinkedList()
    {
        var cll = new CircularLinkedList<string>();
        cll.AddLast("Monday");
        cll.AddLast("Tuesday");
        cll.AddLast("Wednesday");

        AssertEqual(3, cll.Count, "Circular list count");
        AssertEqual("Monday", cll.Current!.Value, "Current starts at head");

        var d2 = cll.StepNext();
        AssertEqual("Tuesday", d2, "Next day Tuesday");
        var d3 = cll.StepNext();
        AssertEqual("Wednesday", d3, "Next day Wednesday");
        var d4 = cll.StepNext();
        AssertEqual("Monday", d4, "Wraps around to Monday in circle!");
    }

    private static void TestStackAndUndoRedo()
    {
        var stack = new CustomStack<int>();
        stack.Push(10);
        stack.Push(20);
        stack.Push(30);

        AssertEqual(30, stack.Peek(), "Stack peek");
        AssertEqual(30, stack.Pop(), "Stack pop 1");
        AssertEqual(20, stack.Pop(), "Stack pop 2");
        AssertEqual(1, stack.Count, "Stack count");

        // Test Undo/Redo Manager
        var undoManager = new UndoRedoManager<string>();
        string state = "State 1";
        undoManager.RecordState(state);

        state = "State 2";
        undoManager.RecordState(state);

        state = "State 3";

        AssertTrue(undoManager.CanUndo, "Can undo");
        state = undoManager.Undo(state)!;
        AssertEqual("State 2", state, "Undo to State 2");

        state = undoManager.Undo(state)!;
        AssertEqual("State 1", state, "Undo to State 1");

        AssertTrue(undoManager.CanRedo, "Can redo");
        state = undoManager.Redo(state)!;
        AssertEqual("State 2", state, "Redo back to State 2");
    }

    private static void TestExpressionEvaluator()
    {
        // proposal: evaluation of a workload expression such as (12 x 3) + (10 x 4)
        double r1 = ExpressionEvaluator.Evaluate("(12 * 3) + (10 * 4)");
        AssertEqual(76.0, r1, "Workload (12 * 3) + (10 * 4) = 76");

        double r2 = ExpressionEvaluator.Evaluate("(12 x 3) + (10 x 4) + (15 x 3)");
        AssertEqual(121.0, r2, "Workload with 'x' operator");

        double r3 = ExpressionEvaluator.Evaluate("100 + (25 * 4) / 2");
        AssertEqual(150.0, r3, "Operator precedence");
    }

    private static void TestQueues()
    {
        // Linear queue
        var q = new CustomQueue<int>();
        q.Enqueue(1);
        q.Enqueue(2);
        q.Enqueue(3);
        AssertEqual(1, q.Dequeue(), "FIFO queue dequeue");

        // Circular queue
        var cq = new CircularQueue<string>(3);
        AssertTrue(cq.Enqueue("A"), "Enqueue A");
        AssertTrue(cq.Enqueue("B"), "Enqueue B");
        AssertTrue(cq.Enqueue("C"), "Enqueue C");
        AssertTrue(cq.IsFull, "Circular queue is full");
        AssertEqual("A", cq.Dequeue(), "Dequeue A");
        AssertTrue(cq.Enqueue("D"), "Enqueue D after wrap-around");
        AssertEqual("B", cq.Dequeue(), "Dequeue B");

        // Deque
        var deque = new CustomDeque<string>();
        deque.AddFront("Front1");
        deque.AddBack("Back1");
        deque.AddFront("Front2");
        AssertEqual("Front2", deque.RemoveFront(), "Deque remove front");
        AssertEqual("Back1", deque.RemoveBack(), "Deque remove back");

        // Priority Queue
        var pq = new PriorityQueue<string>();
        pq.Enqueue("Chest", 50);
        pq.Enqueue("Legs", 90);
        pq.Enqueue("Core", 30);
        AssertEqual("Legs", pq.Dequeue(), "Highest priority 90 dequeued first");
        AssertEqual("Chest", pq.Dequeue(), "Second highest 50 dequeued next");
    }

    private static void TestBinarySearchTree()
    {
        var bst = new BinarySearchTree<int, string>();
        bst.Insert(30, "Plan 30m");
        bst.Insert(20, "Plan 20m");
        bst.Insert(45, "Plan 45m");
        bst.Insert(15, "Plan 15m");
        bst.Insert(60, "Plan 60m");

        AssertEqual(5, bst.Count, "BST node count");

        // In-order traversal must be sorted
        var inOrder = bst.InOrderTraversal();
        AssertEqual("Plan 15m", inOrder[0], "First in-order");
        AssertEqual("Plan 60m", inOrder[4], "Last in-order");

        // Range query: plans between 20 and 45 minutes
        var range = bst.GetRange(20, 45);
        AssertEqual(3, range.Count, "Range [20, 45] returns 3 plans");
        AssertEqual("Plan 20m", range[0], "Range item 1");
        AssertEqual("Plan 30m", range[1], "Range item 2");
        AssertEqual("Plan 45m", range[2], "Range item 3");
    }

    private static void TestAvlTree()
    {
        var avl = new AvlTree<int, string>();
        // Insert strictly increasing values (10, 20, 30, 40, 50, 60, 70)
        // A plain BST would degenerate into height 7
        // An AVL tree must rebalance via rotations to height <= 4!
        for (int i = 1; i <= 7; i++)
        {
            avl.Insert(i * 10, $"Plan {i * 10}m");
        }

        AssertEqual(7, avl.Count, "AVL node count");
        AssertTrue(avl.GetHeight() <= 4, $"AVL height is balanced ({avl.GetHeight()} <= 4)");

        var inOrder = avl.InOrderTraversal();
        AssertEqual("Plan 10m", inOrder[0], "AVL in-order first");
        AssertEqual("Plan 70m", inOrder[6], "AVL in-order last");
    }

    private static void TestHashTables()
    {
        // Chaining
        var chaining = new ChainingHashTable<string, string>();
        chaining.Insert("Wall Push-up", "Chest/Arms");
        chaining.Insert("Chair Squat", "Legs");
        chaining.Insert("Plank", "Core");

        AssertTrue(chaining.TryGetValue("Plank", out string? v1), "Chaining find Plank");
        AssertEqual("Core", v1, "Chaining Plank muscle");
        AssertTrue(!chaining.ContainsKey("NonExistent"), "Chaining key not found");

        // Open Addressing
        var openAddr = new OpenAddressingHashTable<string, string>();
        openAddr.Insert("Wall Push-up", "Chest/Arms");
        openAddr.Insert("Chair Squat", "Legs");
        openAddr.Insert("Plank", "Core");

        AssertTrue(openAddr.TryGetValue("Chair Squat", out string? v2), "Open addressing find Chair Squat");
        AssertEqual("Legs", v2, "Open addressing muscle");

        openAddr.Remove("Chair Squat");
        AssertTrue(!openAddr.ContainsKey("Chair Squat"), "Tombstone deletion verified");
    }

    private static void TestSortingAlgorithms()
    {
        int[] original = { 45, 12, 85, 32, 89, 39, 69, 44, 42, 1, 99 };
        int[] sorted = (int[])original.Clone();
        Array.Sort(sorted);

        // Bubble Sort
        int[] a1 = (int[])original.Clone();
        SortingAlgorithms.BubbleSort(a1);
        AssertArraysEqual(sorted, a1, "Bubble Sort");

        // Insertion Sort
        int[] a2 = (int[])original.Clone();
        SortingAlgorithms.InsertionSort(a2);
        AssertArraysEqual(sorted, a2, "Insertion Sort");

        // Selection Sort
        int[] a3 = (int[])original.Clone();
        SortingAlgorithms.SelectionSort(a3);
        AssertArraysEqual(sorted, a3, "Selection Sort");

        // Merge Sort
        int[] a4 = (int[])original.Clone();
        SortingAlgorithms.MergeSort(a4);
        AssertArraysEqual(sorted, a4, "Merge Sort");

        // Quick Sort
        int[] a5 = (int[])original.Clone();
        SortingAlgorithms.QuickSort(a5);
        AssertArraysEqual(sorted, a5, "Quick Sort");

        // Heap Sort
        int[] a6 = (int[])original.Clone();
        SortingAlgorithms.HeapSort(a6);
        AssertArraysEqual(sorted, a6, "Heap Sort");
    }

    private static void AssertArraysEqual(int[] expected, int[] actual, string algorithmName)
    {
        AssertEqual(expected.Length, actual.Length, $"{algorithmName} length");
        for (int i = 0; i < expected.Length; i++)
        {
            if (expected[i] != actual[i])
                throw new Exception($"{algorithmName} failed at index {i}. Expected: {expected[i]}, Actual: {actual[i]}");
        }
    }

    private static void TestSearchingAlgorithms()
    {
        int[] arr = { 10, 20, 30, 40, 50, 60, 70, 80 };

        var m1 = SearchingAlgorithms.LinearSearch(arr, 50);
        AssertEqual(4, m1.FoundIndex, "Linear search found index");

        var m2 = SearchingAlgorithms.BinarySearch(arr, 70);
        AssertEqual(6, m2.FoundIndex, "Binary search found index");

        var m3 = SearchingAlgorithms.BinarySearch(arr, 999);
        AssertEqual(-1, m3.FoundIndex, "Binary search not found");
    }

    private static void TestMultiplicationAlgorithms()
    {
        string n1 = "123456789";
        string n2 = "987654321";

        string gs = MathAlgorithms.MultiplyGradeSchool(n1, n2);
        string karatsuba = MathAlgorithms.MultiplyKaratsuba(n1, n2);

        AssertEqual("121932631112635269", gs, "Grade-school multiplication product");
        AssertEqual(gs, karatsuba, "Karatsuba matches Grade-school product exactly");
    }

    private static void TestGraphAlgorithms()
    {
        var dm = DataManager.Instance;
        var graph = dm.ExerciseProgressionGraph;

        // BFS: Find substitute for "Standard Push-up"
        var substitutes = GraphAlgorithms.BreadthFirstSearch(graph, "Standard Push-up");
        AssertTrue(substitutes.Count > 0, "BFS found substitutes for Standard Push-up");
        AssertTrue(substitutes.Contains("Knee Push-up") || substitutes.Contains("Diamond Push-up") || substitutes.Contains("Incline Push-up"),
            "Substitutes include push-up family variations");

        // Dijkstra: Level-Up path from "Wall Push-up" to "Standard Push-up"
        var dijkstra = GraphAlgorithms.Dijkstra(graph, "Wall Push-up", "Standard Push-up");
        AssertTrue(dijkstra.IsReachable, "Path is reachable");
        AssertEqual("Wall Push-up", dijkstra.Path[0], "Path starts at Wall Push-up");
        AssertEqual("Standard Push-up", dijkstra.Path[dijkstra.Path.Count - 1], "Path ends at Standard Push-up");
        AssertTrue(dijkstra.StepDescriptions.Count > 0, "Dijkstra generated step descriptions");

        // Connected Components
        var components = GraphAlgorithms.FindConnectedComponents(graph);
        AssertTrue(components.Count > 0, "Exercise families connected components found");
    }

    private static void TestWorkedExamplePlanGeneration()
    {
        // Proposal Section 9 Worked Example:
        // 32-year-old woman, 160 cm, 70 kg, walks 2 days a week, goal: lose weight, 3 days/wk, 30 min, chair only, sore knees
        var profile = new UserProfile
        {
            Name = "Athlete",
            Age = 32,
            Gender = GenderType.Female,
            HeightCm = 160.0,
            WeightKg = 70.0,
            CurrentActivityDays = 2,
            CurrentActivityKind = "walking",
            Goal = GoalType.LoseWeight,
            WorkoutDaysPerWeek = 3,
            MinutesPerSession = 30,
            HasChairOrBench = true,
            HasKneeLimitation = true
        };
        profile.DeriveFitnessLevel();

        AssertEqual(FitnessLevel.Beginner, profile.StartingLevel, "Derived starting level is Beginner");
        AssertEqual(27.3, profile.CalculateBmi(), "Calculated BMI ~ 27.3");
        AssertEqual("Overweight", profile.GetBmiCategory(), "BMI Category Overweight");

        var generator = new PlanGeneratorService();
        var plan = generator.GeneratePlan(profile, "Personalized Workout Plan");

        AssertEqual(7, plan.Days.Count, "Plan has 7 days");
        AssertEqual(3, plan.WorkoutDaysCount, "Plan has 3 active workout days");

        // Monday (0), Wednesday (2), Friday (4) are active; Tue, Thu, Sat, Sun are rest
        AssertTrue(!plan.Days[0].IsRestDay, "Monday is an active workout day");
        AssertTrue(plan.Days[1].IsRestDay, "Tuesday is a rest day");
        AssertTrue(!plan.Days[2].IsRestDay, "Wednesday is an active workout day");
        AssertTrue(plan.Days[3].IsRestDay, "Thursday is a rest day");
        AssertTrue(!plan.Days[4].IsRestDay, "Friday is an active workout day");
        AssertTrue(plan.Days[5].IsRestDay, "Saturday is a rest day");
        AssertTrue(plan.Days[6].IsRestDay, "Sunday is a rest day");

        // Verify knee limitation: No bodyweight squats or jumping jacks
        for (int d = 0; d < 7; d++)
        {
            var day = plan.Days[d];
            for (int e = 0; e < day.Exercises.Count; e++)
            {
                var name = day.Exercises[e].ExerciseName;
                AssertTrue(!name.Contains("Jumping Jacks", StringComparison.OrdinalIgnoreCase), $"No jumping jacks in day {d} due to knee flag");
                AssertTrue(!name.Equals("Bodyweight Squat", StringComparison.OrdinalIgnoreCase), $"No bodyweight squat in day {d} due to knee flag");
                AssertTrue(!name.Contains("Jump Squat", StringComparison.OrdinalIgnoreCase), $"No jump squat in day {d} due to knee flag");
            }
        }

        // Verify warmup and cooldown are included
        var mon = plan.Days[0];
        AssertEqual("Warm-up", mon.Exercises[0].Phase, "First exercise is Warm-up");
        AssertEqual("Cool-down", mon.Exercises[mon.Exercises.Count - 1].Phase, "Last exercise is Cool-down");
    }

    private static void TestPlanAdaptation()
    {
        var dm = DataManager.Instance;
        var profile = dm.CurrentProfile;
        var generator = new PlanGeneratorService();
        var basePlan = generator.GeneratePlan(profile);

        var adapter = new PlanAdaptationService();

        // 1. Simulate All Sessions Just Right -> Small step up
        var justRightLogs = new CustomArray<WorkoutSessionLog>();
        for (int i = 0; i < basePlan.WorkoutDaysCount; i++)
        {
            justRightLogs.Add(new WorkoutSessionLog { Rating = SessionRating.JustRight });
        }
        var outcome1 = adapter.AdaptForNextWeek(basePlan, justRightLogs, profile);
        AssertTrue(outcome1.AdjustmentsMade.Count > 0, "Adjustments made for 'just right' week");
        AssertTrue(outcome1.SummaryMessage.Contains("progressive overload", StringComparison.OrdinalIgnoreCase) ||
                   outcome1.SummaryMessage.Contains("intensity", StringComparison.OrdinalIgnoreCase), "Positive adaptation message");

        // 2. Simulate 2 Sessions Too Hard -> Easier week
        var hardLogs = new CustomArray<WorkoutSessionLog>();
        hardLogs.Add(new WorkoutSessionLog { Rating = SessionRating.TooHard });
        hardLogs.Add(new WorkoutSessionLog { Rating = SessionRating.TooHard });
        var outcome2 = adapter.AdaptForNextWeek(basePlan, hardLogs, profile);
        AssertTrue(outcome2.SummaryMessage.Contains("gentler", StringComparison.OrdinalIgnoreCase) ||
                   outcome2.SummaryMessage.Contains("recovery", StringComparison.OrdinalIgnoreCase), "Easier week message for hard ratings");
    }

    private static void TestAuthenticationDsa()
    {
        // 1. Test Hand-written Prefix Tree (Trie)
        var trie = new Trie();
        trie.Insert("athlete1");
        trie.Insert("athlete2");
        trie.Insert("athlete3");
        trie.Insert("athlete4");

        AssertEqual(4, trie.WordCount, "Trie contains 4 words");
        AssertTrue(trie.Contains("athlete1", out int d1), "Trie finds 'athlete1'");
        AssertEqual(8, d1, "Trie traversed depth 8 for 'athlete1' (O(L) complexity)");

        AssertTrue(trie.StartsWith("ath", out int d2), "Trie prefix matching for 'ath'");
        AssertEqual(3, d2, "Trie traversed depth 3 for prefix 'ath'");

        AssertTrue(!trie.Contains("unknown_user", out _), "Trie correctly returns false for absent word");

        // 2. Test AuthService integration (SignUp -> LogOut -> LogIn -> Wrong Password -> Duplicate)
        var auth = AuthService.Instance;
        string testEmail = $"athlete_{Guid.NewGuid():N}@homefit.edu";
        string testUsername = $"ath_{Guid.NewGuid():N}".Substring(0, 10);
        var (signUpSuccess, _, newUser) = auth.SignUp("Athlete 1", testEmail, testUsername, "password123", "BuildMuscle", "Intermediate");
        AssertTrue(signUpSuccess, "Sign up succeeds and inserts into Hash Table + Trie");

        auth.LogOut();
        var (loginSuccess, _, user) = auth.LogIn(testEmail, "password123");
        AssertTrue(loginSuccess, "Login succeeds via O(1) Chaining Hash Table");
        AssertEqual("Athlete 1", user!.Name, "User name matches Athlete 1");

        var (failLogin, _, _) = auth.LogIn(testEmail, "wrongpassword");
        AssertTrue(!failLogin, "Login fails with incorrect password");

        var (secondSignUp, _, _) = auth.SignUp("Duplicate User", testEmail, testUsername, "password123", "BuildMuscle", "Intermediate");
        AssertTrue(!secondSignUp, "Duplicate username rejected by Trie collision check");
    }

    private static void TestAllLinkedLists()
    {
        TestSinglyLinkedList();
        TestDoublyLinkedList();
        TestCircularLinkedList();
    }

    private static void TestStackAndExpressions()
    {
        TestStackAndUndoRedo();
        TestExpressionEvaluator();
    }

    private static void TestAllTrees()
    {
        TestBinarySearchTree();
        TestAvlTree();

        // Array-backed BST
        var arrBst = new ArrayBinarySearchTree<int, string>();
        int[] keys = { 30, 15, 45, 10, 20, 40, 60 };
        foreach (int k in keys) arrBst.Insert(k, $"Plan {k}m");
        AssertEqual(7, arrBst.Count, "ArrayBST count");
        AssertTrue(arrBst.SearchIterative(20, out string vArr), "ArrayBST iterative search");
        AssertEqual("Plan 20m", vArr, "ArrayBST search value");
        AssertEqual(4, arrBst.GetRange(15, 40).Count, "ArrayBST range [15,40]");

        // Red-Black Tree
        var rb = new RedBlackTree<int, string>();
        for (int i = 1; i <= 15; i++) rb.Insert(i * 5, $"RB {i * 5}");
        AssertEqual(15, rb.Count, "RB-Tree count");
        AssertTrue(rb.VerifyRedBlackProperties(out int bh), "RB-Tree invariants valid");
        AssertTrue(bh >= 2, $"RB-Tree black height >= 2 (got {bh})");
        AssertTrue(rb.SearchIterative(50, out string rbVal), "RB-Tree iterative search");
        AssertEqual("RB 50", rbVal, "RB-Tree found value");
    }

    private static void TestSkipList()
    {
        var skip = new SkipList<int, string>();
        for (int i = 1; i <= 50; i++) skip.Insert(i * 2, $"Ex {i * 2}");
        AssertEqual(50, skip.Count, "SkipList count");
        AssertTrue(skip.TrySearch(44, out string found, out int steps), "SkipList search 44");
        AssertEqual("Ex 44", found, "SkipList found value");
        AssertTrue(steps > 0, "SkipList recorded traversal steps");
        AssertEqual(6, skip.GetRange(10, 20).Count, "SkipList range [10,20]");
        AssertTrue(skip.Delete(44), "SkipList delete 44");
        AssertTrue(!skip.TrySearch(44, out _, out _), "SkipList 44 removed");
    }

    private static void TestHashTablesAndFunctions()
    {
        TestHashTables();
        int div = HashFunctions.DivisionHash(123, 17);
        int mul = HashFunctions.MultiplicationHash(123, 17);
        AssertTrue(div >= 0 && div < 17, "Division hash in bounds");
        AssertTrue(mul >= 0 && mul < 17, "Multiplication hash in bounds");
        AssertTrue(HashFunctions.PolynomialRollingHash("Push-up") != 0, "Polynomial hash non-zero");
    }

    private static void TestPointersAndMemoryManagement()
    {
        using var ptrArr = new PointerArray<int>(4);
        for (int i = 0; i < 20; i++) ptrArr.Add(i * 3);
        AssertEqual(20, ptrArr.Count, "PointerArray count after resize");
        AssertEqual(27, ptrArr[9], "PointerArray pointer arithmetic index");
        AssertEqual(9, ptrArr.LinearSearchIterative(27), "PointerArray iterative search");
        AssertEqual(12, ptrArr.LinearSearchRecursive(36), "PointerArray recursive search");
        ptrArr.ReverseInPlace();
        AssertEqual(57, ptrArr[0], "PointerArray reversed first");

        using var ptrList = new PointerLinkedList();
        ptrList.AddLast(10, 100.5);
        ptrList.AddLast(20, 200.5);
        ptrList.AddFirst(5, 50.5);
        AssertEqual(3, ptrList.Count, "PointerLinkedList count");
        AssertTrue(ptrList.SearchIterative(20, out double mv1) && Math.Abs(mv1 - 200.5) < 1e-6, "PointerLinkedList iterative search");
        AssertTrue(ptrList.SearchRecursive(5, out double mv2) && Math.Abs(mv2 - 50.5) < 1e-6, "PointerLinkedList recursive search");
        AssertTrue(ptrList.Remove(20), "PointerLinkedList remove frees heap node");
        AssertEqual(1L, ptrList.TotalDeallocations, "Deallocation tracked");
    }

    private static void TestMatrixOperations()
    {
        var a = new CustomMatrix(new double[,] { { 1, 2, 3 }, { 4, 5, 6 } });
        var t = a.Transpose();
        AssertEqual(3, t.Rows, "Transpose rows");
        AssertEqual(2, t.Cols, "Transpose cols");
        AssertEqual(4.0, t[0, 1], "Transpose value");

        var prod = a.Multiply(t);
        AssertEqual(2, prod.Rows, "Matrix multiply rows");
        AssertEqual(2, prod.Cols, "Matrix multiply cols");
        AssertTrue(prod.IsSymmetric(), "A * A^T is symmetric");
        AssertEqual(14.0 + 77.0, prod.Trace(), "Matrix trace");

        var dm = DataManager.Instance;
        if (dm.CurrentPlan == null) dm.CurrentPlan = new PlanGeneratorService(dm).GeneratePlan(dm.CurrentProfile);
        var weeklyMatrix = dm.BuildWeeklyMuscleLoadMatrix();
        AssertEqual(7, weeklyMatrix.Rows, "Weekly matrix has 7 days");
        AssertEqual(8, weeklyMatrix.Cols, "Weekly matrix has 8 muscle groups");
        AssertTrue(dm.ComputeTotalMatrixVolume(weeklyMatrix) > 0, "Weekly matrix total load > 0");
    }

    private static void TestLinearAndRecursiveSorting()
    {
        int[] baseArr = { 170, 45, 75, 90, 802, 24, 2, 66 };
        int[] expected = (int[])baseArr.Clone();
        Array.Sort(expected);

        int[] c = (int[])baseArr.Clone();
        SortingAlgorithms.CountingSort(c);
        AssertArraysEqual(expected, c, "Counting Sort");

        int[] r = (int[])baseArr.Clone();
        SortingAlgorithms.RadixSort(r);
        AssertArraysEqual(expected, r, "Radix Sort");

        int[] br = (int[])baseArr.Clone();
        SortingAlgorithms.BubbleSortRecursive(br);
        AssertArraysEqual(expected, br, "Recursive Bubble Sort");

        int[] ir = (int[])baseArr.Clone();
        SortingAlgorithms.InsertionSortRecursive(ir);
        AssertArraysEqual(expected, ir, "Recursive Insertion Sort");

        int[] sr = (int[])baseArr.Clone();
        SortingAlgorithms.SelectionSortRecursive(sr);
        AssertArraysEqual(expected, sr, "Recursive Selection Sort");

        int[] mi = (int[])baseArr.Clone();
        SortingAlgorithms.MergeSortIterative(mi);
        AssertArraysEqual(expected, mi, "Iterative Merge Sort");

        int[] qi = (int[])baseArr.Clone();
        SortingAlgorithms.QuickSortIterative(qi);
        AssertArraysEqual(expected, qi, "Iterative Quick Sort");
    }

    private static void TestExtendedSearchAndSelect()
    {
        int[] arr = { 5, 12, 18, 25, 33, 47, 59, 71 };
        AssertEqual(4, SearchingAlgorithms.LinearSearchRecursive(arr, 33).FoundIndex, "Recursive linear search");
        AssertEqual(5, SearchingAlgorithms.BinarySearchRecursive(arr, 47).FoundIndex, "Recursive binary search");

        var sll = new SinglyLinkedList<int>();
        foreach (int x in arr) sll.AddLast(x);
        AssertEqual(3, SearchingAlgorithms.LinearSearchLinkedListIterative(sll, 25).FoundIndex, "LinkedList linear search iter");
        AssertEqual(6, SearchingAlgorithms.LinearSearchLinkedListRecursive(sll, 59).FoundIndex, "LinkedList linear search rec");
        AssertEqual(2, SearchingAlgorithms.BinarySearchLinkedListIterative(sll, 18).FoundIndex, "LinkedList binary search iter");
        AssertEqual(7, SearchingAlgorithms.BinarySearchLinkedListRecursive(sll, 71).FoundIndex, "LinkedList binary search rec");

        int[] unsorted = { 40, 10, 80, 20, 90, 30, 50 };
        AssertEqual(30, SearchingAlgorithms.QuickSelectKthSmallest(unsorted, 3), "QuickSelect 3rd smallest");
        AssertEqual(80, SearchingAlgorithms.QuickSelectKthLargest(unsorted, 2), "QuickSelect 2nd largest");
        AssertEqual(40, SearchingAlgorithms.MedianOfMediansSelect(unsorted, 4), "BFPRT Median-of-Medians 4th smallest");

        AssertEqual(84L, MathAlgorithms.MultiplyIterative(12, 7), "Iterative multiplication");
        AssertEqual(84L, MathAlgorithms.MultiplyRecursive(12, 7), "Recursive multiplication");
    }

    private static void TestComplexityAnalysis()
    {
        var mergeCase = ComplexityAnalysis.AnalyzeRecurrence(2, 2, 1.0, 64);
        AssertEqual(2, mergeCase.MasterCase, "MergeSort Master Theorem Case 2");
        AssertTrue(mergeCase.ThetaBound.Contains("log n"), "MergeSort Theta(n log n)");
        AssertTrue(mergeCase.TreeLevels.Count > 1, "Recursion tree levels built");

        var karatsubaCase = ComplexityAnalysis.AnalyzeRecurrence(3, 2, 1.0, 64);
        AssertEqual(1, karatsubaCase.MasterCase, "Karatsuba Master Theorem Case 1");

        var selectCase = ComplexityAnalysis.AnalyzeRecurrence(1, 2, 1.0, 64);
        AssertEqual(3, selectCase.MasterCase, "QuickSelect Master Theorem Case 3");
    }

    private static void TestMiniExcelScraperAndReport()
    {
        var dm = DataManager.Instance;
        if (dm.CurrentPlan == null) dm.CurrentPlan = new PlanGeneratorService(dm).GeneratePlan(dm.CurrentProfile);

        var excel = new MiniExcelEngine(8, 6);
        excel.LoadFromWorkoutPlan(dm.CurrentPlan, 0);
        excel.SetCell("B2", "4");
        excel.SetCell("C2", "12");
        excel.SetCell("E2", "=B2*C2");
        AssertEqual("48", excel.EvaluateCell(1, 4).DisplayValue, "Mini Excel formula =B2*C2");

        var scraped = WebScraperService.ScrapeExercisesFromHtml(WebScraperService.SampleFitnessCatalogHtml);
        AssertTrue(scraped.ExtractedCount >= 5, "Web scraper extracted HTML table rows");

        var topo = GraphAlgorithms.TopologicalSort(dm.ExercisePrerequisiteDag);
        AssertTrue(topo.Order.Count > 0 && !topo.HasCycle, "DAG topological sort");

        var sccs = GraphAlgorithms.FindStronglyConnectedComponents(dm.ExercisePrerequisiteDag);
        AssertTrue(sccs.Count > 0, "Kosaraju SCC");

        var kruskal = GraphAlgorithms.MinimumSpanningTreeKruskal(dm.ExerciseProgressionGraph);
        var prim = GraphAlgorithms.MinimumSpanningTreePrim(dm.ExerciseProgressionGraph);
        AssertTrue(kruskal.Edges.Count > 0 && prim.Edges.Count > 0, "Kruskal & Prim MST");

        var bf = GraphAlgorithms.BellmanFord(dm.ExerciseProgressionGraph, "Wall Push-up", "Standard Push-up");
        AssertTrue(bf.IsReachable, "Bellman-Ford shortest path");

        var floyd = GraphAlgorithms.FloydWarshall(dm.ExerciseProgressionGraph);
        AssertTrue(floyd.Rows == dm.ExerciseProgressionGraph.VertexCount, "Floyd-Warshall matrix");

        string report = FormalReportService.GenerateFormalReport(dm);
        AssertTrue(report.Contains("FORMAL FITNESS & DSA ENGINEERING REPORT"), "Formal report generated");
    }
}
