# HomeFit Planner
### A Personalised Home Workout Planning System

[![.NET](https://img.shields.io/badge/.NET-8.0%20%7C%2010.0-blue)](HomeFitPlanner.sln)
[![Course](https://img.shields.io/badge/Subject-CSC%20200L%20DSA-indigo)](HomeFitPlanner.sln)
[![UI](https://img.shields.io/badge/UI-Windows%20Forms%20%2B%20Web-teal)](HomeFitPlanner.UI/MainForm.cs)
[![Status](https://img.shields.io/badge/Status-Complete-brightgreen)](HomeFitPlanner.sln)

> **Institute of Data Science | University of Engineering and Technology (UET) Lahore**  
> **Course:** CSC 200L — Data Structures and Algorithms  
> **Class:** Business Data Analytics | **Section:** (B) Fall 2025  
> **Submitted to:** Mr. Muhammad Nazir  
> **Developer:** Ayesha Abdullah  
> **Team:** Arooj Fatima (2025-BDA-93) · Zainab Azhar (2025-BDA-92) · Mozma Matloob (2025-BDA-65)

---

## Overview

**HomeFit Planner** is a fully completed C# desktop and web application that generates, guides, and adapts personalised 7-day home workout plans — no gym equipment or internet connection required. Every data structure and algorithm powering the application is **implemented entirely from scratch** without using any built-in C# collection classes. Each structure solves a real architectural problem in the app rather than existing as a standalone exercise.

The project ships as two interfaces:
- **Windows Forms desktop app** — full-featured, with GDI+ visualisations, guided session player, and interactive analytics.
- **Web app** (`HomeFitPlanner.Web/wwwroot/index.html`) — browser-based version with the same feature set, responsive design, and three switchable colour themes.

---

## Solution Structure

```
HomeFitPlanner/
│
├── HomeFitPlanner.sln
│
├── HomeFitPlanner.Core/               # Class library — all DSA + models + services
│   ├── DataStructures/
│   │   ├── Arrays/                    # CustomArray, JaggedArray, StringSanitizer
│   │   ├── LinkedLists/               # Singly, Doubly, Circular linked lists
│   │   ├── Stacks/                    # CustomStack, UndoRedoManager
│   │   ├── Queues/                    # CustomQueue, CircularQueue, CustomDeque, PriorityQueue
│   │   ├── Heaps/                     # MinHeap, MaxHeap
│   │   ├── Trees/                     # BinarySearchTree, AvlTree, Trie
│   │   ├── HashTables/                # ChainingHashTable, OpenAddressingHashTable
│   │   └── Graphs/                    # Graph (adjacency list), DijkstraResult
│   ├── Algorithms/
│   │   ├── SortingAlgorithms.cs       # Bubble, Insertion, Selection, Merge, Quick, Heap sort
│   │   ├── SearchingAlgorithms.cs     # Linear Search, Binary Search
│   │   ├── MathAlgorithms.cs          # Grade-school & Karatsuba multiplication
│   │   └── GraphAlgorithms.cs         # BFS, DFS, Dijkstra, Connected Components
│   ├── Models/                        # Exercise, WorkoutPlan, UserProfile, DayPlan, etc.
│   └── Services/                      # PlanGeneratorService, PlanAdaptationService,
│                                      # ExpressionEvaluator, BenchmarkService, DataManager
│
├── HomeFitPlanner.UI/                 # Windows Forms application
│   ├── MainForm.cs                    # Sidebar shell + single-click navigation
│   ├── LoginOverlay.cs                # Full-screen auth gate (login + register)
│   ├── Controls/
│   │   ├── UITheme.cs                 # 4-theme colour system + font + button helpers
│   │   ├── GraphRenderer.cs           # GDI+ exercise relationship graph canvas
│   │   ├── TreeRenderer.cs            # GDI+ BST / AVL tree visualisation
│   │   └── ChartRenderer.cs           # GDI+ bar & line charts
│   └── Screens/                       # 9 screens (profile → dashboard → library → analytics)
│
├── HomeFitPlanner.Web/
│   └── wwwroot/index.html             # Self-contained web version (HTML + Tailwind + vanilla JS)
│
└── HomeFitPlanner.Tests/
    └── Program.cs                     # 18 automated verification suites (console runner)
```

---

## Data Structures & Algorithms — Full Implementation Matrix

| Course Topic | Hand-Written Implementation | Use in HomeFit Planner | Complexity |
|:---|:---|:---|:---|
| **Dynamic Arrays** | `CustomArray<T>` | Exercise catalogue and filter results with geometric doubling | Index $O(1)$, Append $O(1)$ amortised, Search $O(N)$ |
| **Jagged Arrays** | `JaggedArray<T>` | 7-day weekly schedule grid where each day holds a variable exercise count | Access $O(1)$, zero wasted cells |
| **String Cleaning** | `StringSanitizer` | Trimming, whitespace compaction, and case-insensitive substring matching | $O(N)$ scan |
| **Singly Linked List** | `SinglyLinkedList<T>` | Forward-only exercise chains and queue backing store | Insert/delete head $O(1)$, search $O(N)$ |
| **Doubly Linked List** | `DoublyLinkedList<T>` | Guided workout player — Next / Previous navigation, $O(1)$ node removal when an exercise hurts | Insert/delete $O(1)$, traversal $O(N)$ |
| **Circular Linked List** | `CircularLinkedList<T>` | Repeating weekly schedule cycle (`Tail.Next = Head`) | Wrap-around $O(1)$ |
| **LIFO Stack** | `CustomStack<T>`, `UndoRedoManager<T>` | Undo and Redo for plan swaps, additions, and deletions | Push/Pop $O(1)$ |
| **Expression Evaluator** | `ExpressionEvaluator` | Two-stack arithmetic parser evaluating volume expressions like `(12 × 3) + (10 × 4)` | $O(N)$ |
| **Queue** | `CustomQueue<T>` | Ordered workout sequencing | Enqueue/Dequeue $O(1)$ |
| **Circular Queue** | `CircularQueue<T>` | Modulo ring-buffer for interval set rotations, no pointer drift | $O(1)$ bounded |
| **Deque** | `CustomDeque<T>` | Insert urgent warm-ups at the front, cool-downs at the back | Front/back ops $O(1)$ |
| **Priority Queue** | `PriorityQueue<T>` | Schedule under-recovered muscle groups by priority | Insert $O(\log N)$, Extract-Max $O(\log N)$ |
| **Min / Max Heap** | `MinHeap<T>`, `MaxHeap<T>` | Heap Sort backing; priority queue; root extraction of extreme element | Insert/extract $O(\log N)$ |
| **Binary Search Tree** | `BinarySearchTree<K,V>` | Saved plans indexed by duration; in-order traversal yields sorted list; range query $[min, max]$ | Search/insert $O(\log N)$ avg |
| **AVL Tree** | `AvlTree<K,V>` | Self-balancing saved plan store; LL, RR, LR, RL rotations; height $\le 1.44 \log_2 N$ | Guaranteed $O(\log N)$ |
| **Trie** | `Trie` | Prefix-based live username availability check and exercise name autocomplete | Insert/lookup $O(L)$ |
| **Chaining Hash Table** | `ChainingHashTable<K,V>` | $O(1)$ exercise lookup by name via DJB2 hash; linked bucket collision resolution | Avg $O(1)$, worst $O(N)$ |
| **Open Addressing Hash Table** | `OpenAddressingHashTable<K,V>` | Same lookup with linear/quadratic probing and tombstone deletions — contrasted vs chaining in Performance Lab | Avg $O(1)$ |
| **Adjacency List Graph** | `Graph<T>` | Exercise relationship network: nodes = exercises, edges = movement similarity | BFS/DFS $O(V + E)$ |
| **BFS** | `GraphAlgorithms.BFS` | Nearest valid substitutes for an exercise the user cannot perform | $O(V + E)$ |
| **DFS** | `GraphAlgorithms.DFS` | Connected exercise cluster exploration | $O(V + E)$ |
| **Dijkstra** | `GraphAlgorithms.Dijkstra` | Optimal difficulty-progression path from entry move to target move (Level-Up) | $O((V + E) \log V)$ |
| **Linear / Binary Search** | `SearchingAlgorithms` | Live search across unsorted and sorted exercise lists | Linear $O(N)$, Binary $O(\log N)$ |
| **Sorting (5 algorithms)** | `SortingAlgorithms` | Exercise library sorted by name, difficulty (asc/desc), and duration (asc/desc) | Bubble/Insert/Select $O(N^2)$; Merge/Quick/Heap $O(N \log N)$ |
| **Karatsuba Multiplication** | `MathAlgorithms.Karatsuba` | Divide-and-conquer large-integer multiplication vs grade-school baseline | $O(N^{1.585})$ vs $O(N^2)$ |
| **Recursive Overload** | `PlanAdaptationService` | Progressive overload scaling: $W(n) = W(n{-}1) \times (1 + r) + b$ | $O(n)$ depth |

---

## Application Screens

### 1 — Welcome & Profile Setup
Five-step wizard: name and age, body metrics (height, weight, instant BMI + category), current activity baseline, fitness goal (Build Muscle / Lose Weight / Stay Fit / Boost Cardio), and equipment + joint limitation checkboxes. Mifflin-St Jeor TDEE formula calculated inline. Users aged 50+ automatically lose high-impact moves and gain longer rest intervals.

### 2 — Dashboard
Hero card for today's workout, session progress bar, streak counter, goal and BMI badge, rotating coaching tips, and quick-launch shortcuts to all major screens.

### 3 — Weekly Plan
Seven-day colour-coded grid (Strength = Blue, Cardio = Orange, Mixed = Purple, Rest = Gray). Each day is expandable. Supports Swap (closest safe substitute), Add, Remove, Undo/Redo (hand-written stacks), Save to BST/AVL store, and Adapt Next Week.

### 4 — Guided Workout Session
Step-through player with phase badge (Warm-up / Main / Cool-down), live rep/time countdown, rest-period timer, Next/Previous (doubly linked list), Skip, Remove hurting exercise, and Undo Remove. Completion screen shows session volume evaluated by the expression parser plus a satisfaction rating.

### 5 — Exercise Library
52 built-in home exercises. Live name search (linear search), multi-criteria filtering (muscle group, equipment, type, difficulty), and five sort modes: QuickSort (Name A–Z), MergeSort (Difficulty ↑), HeapSort (Difficulty ↓), InsertionSort (Duration ↑), SelectionSort (Duration ↓). Full detail view with form instructions, variation links, and safety flags. Add / Edit / Delete custom exercises.

### 6 — Substitutes & Level-Up
**Substitutes tab** — BFS finds nearest compatible alternative exercises for any move a user cannot perform, respecting equipment and joint flags.  
**Level-Up tab** — Dijkstra computes the safest difficulty-step path between two exercises (e.g. Wall Push-up → Standard Push-up).  
Interactive GDI+ canvas renders the exercise graph with highlighted active paths.

### 7 — Analytics & Progress
Metric cards (total sessions, total minutes, current streak, best streak), custom GDI+ weekly bar chart, body-weight line chart with trend points, weekly weight-logging dialog with automatic BMI update, and full session history table with ratings and evaluated workload expressions.

### 8 — Saved Plans
Table of bookmarked plans. Exact and range-based duration search executed directly on the BST. Reload any plan as active or delete it. GDI+ tree canvas renders live BST vs AVL node hierarchies with heights and balance factors.

### 9 — Performance Lab
Empirical microsecond benchmarking across five comparison suites: sorting algorithms, search methods, BST vs AVL tree height, hash collision strategies (chaining vs open addressing), and grade-school vs Karatsuba multiplication. Adjustable input size ($N = 100$–$10{,}000$). Custom GDI+ bar chart plots empirical runtimes against theoretical Big-O curves.

---

## Web Version

`HomeFitPlanner.Web/wwwroot/index.html` is a fully self-contained browser app (Tailwind CSS + vanilla JS + localStorage). It carries the same feature set as the desktop version and includes:

- **Full-page split-screen auth** — metallic feature card showcase on the left (all 10 app features, Barlow Condensed headings, SVG icons, sheen-card borders matching the app interior), login/signup form on the right.
- **Three switchable colour themes:** Neon Volt (chartreuse + electric purple), Raspberry (deep pink + turquoise), and Dusk (antique gold + dusty purple) — all resolved via CSS custom properties so every element updates instantly.
- **Typography:** Barlow Condensed (headings + labels), Inter (body), Playfair Display (accents), JetBrains Mono (code/metrics) — same font stack as the desktop app.
- Metallic chamfer geometry (`clip-path`), glow animations, and scan-line texture consistent across both interfaces.

---

## How to Run

### Desktop Application (Windows)
```bash
dotnet run --project HomeFitPlanner.UI
```

### Web Version
Open `HomeFitPlanner.Web/wwwroot/index.html` directly in any modern browser — no server required.

### Automated Test Suite (any OS)
```bash
dotnet run --project HomeFitPlanner.Tests --framework net10.0
```

---

## Compliance Summary

| Requirement | Status |
|:---|:---|
| Language: C# (.NET 8.0 / 10.0) | ✅ |
| Zero built-in collections in core logic | ✅ |
| All DSA topics from course Table 8 implemented | ✅ |
| 9 complete interactive application screens | ✅ |
| Custom GDI+ graph, tree, and chart visualisations | ✅ |
| Safety & limitation rules (joint, age, equipment) | ✅ |
| Progressive overload + weekly adaptation (Table 3) | ✅ |
| Workload expression evaluator | ✅ |
| Performance Lab with empirical Big-O benchmarking | ✅ |
| Web version with responsive design and 3 themes | ✅ |
| Git version control with descriptive commits | ✅ |

---

*Developed by Institute of Data Science Students — UET Lahore, Session 2025–2029*
