# HomeFit Planner
### A Personalised Home Workout Planning System with AI Feedback

[![.NET](https://img.shields.io/badge/.NET-8.0%20%7C%2010.0-blue)](HomeFitPlanner.sln)
[![Course](https://img.shields.io/badge/Subject-CSC%20200L%20DSA-indigo)](HomeFitPlanner.sln)
[![UI](https://img.shields.io/badge/UI-Windows%20Forms%20%2B%20Web-teal)](HomeFitPlanner.UI/MainForm.cs)
[![Status](https://img.shields.io/badge/Status-Complete-brightgreen)](HomeFitPlanner.sln)
[![AI](https://img.shields.io/badge/Feature-AI%20Feedback%20%2B%20Chatbot-purple)](HomeFitPlanner.Web/wwwroot/index.html)

> **Institute of Data Science | University of Engineering and Technology (UET) Lahore**  
> **Course:** CSC 200L — Data Structures and Algorithms  
> **Class:** Business Data Analytics | **Section:** (B) Fall 2025  
> **Submitted to:** Mr. Muhammad Nazir  
> **Developer:** Ayesha Abdullah (2025-BDA-58)
> **Team:** Arooj Fatima (2025-BDA-93) · Zainab Azhar (2025-BDA-92) · Mozma Matloob (2025-BDA-65)

---

## Overview

**HomeFit Planner** is a fully completed C# desktop and web application that generates, guides, and adapts personalised 7-day home workout plans — no gym equipment or internet connection required. Every data structure and algorithm powering the application is **implemented entirely from scratch** without using any built-in C# collection classes. Each structure solves a real architectural problem in the app rather than existing as a standalone exercise.

The project ships as two interfaces:
- **Windows Forms desktop app** — full-featured, with GDI+ visualisations, guided session player, and interactive analytics.
- **Web app** (`HomeFitPlanner.Web/wwwroot/index.html`) — browser-based version with the same feature set, responsive design, two switchable colour themes, and an AI Feedback page.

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
│   │   ├── Trees/                     # BinarySearchTree, AvlTree, RedBlackTree, Trie, SkipList
│   │   ├── HashTables/                # ChainingHashTable, OpenAddressingHashTable
│   │   └── Graphs/                    # Graph (adjacency list), DijkstraResult
│   ├── Algorithms/
│   │   ├── SortingAlgorithms.cs       # Bubble, Insertion, Selection, Merge, Quick, Heap, Counting, Radix
│   │   ├── SearchingAlgorithms.cs     # Linear, Binary, QuickSelect, MedianOfMedians
│   │   ├── MathAlgorithms.cs          # Grade-school & Karatsuba multiplication, recursive overload
│   │   └── GraphAlgorithms.cs         # BFS, DFS, Dijkstra, Bellman-Ford, Floyd-Warshall,
│   │                                  # Topological Sort, Kosaraju SCC, Kruskal MST, Prim MST
│   ├── Models/                        # Exercise, WorkoutPlan, UserProfile, DayPlan, etc.
│   └── Services/                      # PlanGeneratorService, PlanAdaptationService,
│                                      # ExpressionEvaluator, BenchmarkService, DataManager, AuthService
│
├── HomeFitPlanner.UI/                 # Windows Forms application
│   ├── MainForm.cs                    # Sidebar shell + single-click navigation
│   ├── Controls/
│   │   ├── UITheme.cs                 # 2-theme colour system (Neon Volt + Burgundy Rose) + fonts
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
| **Dynamic Arrays** | `CustomArray<T>` | Exercise catalogue and filter results with geometric doubling | Index $O(1)$, Append $O(1)$ amortised |
| **Jagged Arrays** | `JaggedArray<T>` | 7-day weekly schedule grid where each day holds a variable exercise count | Access $O(1)$ |
| **String Cleaning** | `StringSanitizer` | Trimming, whitespace compaction, case-insensitive substring matching | $O(N)$ |
| **Singly Linked List** | `SinglyLinkedList<T>` | Forward-only exercise chains and queue backing store | Insert/delete head $O(1)$ |
| **Doubly Linked List** | `DoublyLinkedList<T>` | Guided workout player — Next / Previous navigation, $O(1)$ node removal | Insert/delete $O(1)$ |
| **Circular Linked List** | `CircularLinkedList<T>` | Repeating weekly schedule cycle (`Tail.Next = Head`) | Wrap-around $O(1)$ |
| **LIFO Stack** | `CustomStack<T>`, `UndoRedoManager<T>` | Undo and Redo for plan swaps, additions, and deletions | Push/Pop $O(1)$ |
| **Expression Evaluator** | `ExpressionEvaluator` | Two-stack arithmetic parser for volume expressions like `(12 × 3) + (10 × 4)` | $O(N)$ |
| **Queue** | `CustomQueue<T>` | Ordered workout sequencing | Enqueue/Dequeue $O(1)$ |
| **Circular Queue** | `CircularQueue<T>` | Modulo ring-buffer for interval set rotations | $O(1)$ bounded |
| **Deque** | `CustomDeque<T>` | Insert warm-ups at front, cool-downs at back | Front/back ops $O(1)$ |
| **Priority Queue** | `PriorityQueue<T>` | Schedule under-recovered muscle groups by priority | Insert $O(\log N)$, Extract $O(\log N)$ |
| **Min / Max Heap** | `MinHeap<T>`, `MaxHeap<T>` | Heap Sort backing; root extraction of extreme element | Insert/extract $O(\log N)$ |
| **Binary Search Tree** | `BinarySearchTree<K,V>` | Saved plans indexed by duration; range queries $[min, max]$ | Search/insert $O(\log N)$ avg |
| **AVL Tree** | `AvlTree<K,V>` | Self-balancing saved plan store; LL, RR, LR, RL rotations | Guaranteed $O(\log N)$ |
| **Red-Black Tree** | `RedBlackTree<K,V>` | Alternative balanced tree — contrasted against AVL in Performance Lab | $O(\log N)$ |
| **Skip List** | `SkipList<K,V>` | Probabilistic ordered structure for difficulty-keyed exercise lookup | $O(\log N)$ avg |
| **Trie** | `Trie` | Prefix-based live username availability check and exercise autocomplete | Insert/lookup $O(L)$ |
| **Chaining Hash Table** | `ChainingHashTable<K,V>` | $O(1)$ exercise lookup by name via DJB2 hash; linked bucket collision resolution | Avg $O(1)$ |
| **Open Addressing Hash Table** | `OpenAddressingHashTable<K,V>` | Same lookup with linear/quadratic probing and tombstone deletions | Avg $O(1)$ |
| **Adjacency List Graph** | `Graph<T>` | Exercise relationship network: nodes = exercises, edges = movement similarity | BFS/DFS $O(V + E)$ |
| **BFS** | `GraphAlgorithms.BFS` | Nearest valid substitutes for an exercise the user cannot perform | $O(V + E)$ |
| **DFS** | `GraphAlgorithms.DFS` | Connected exercise cluster exploration | $O(V + E)$ |
| **Dijkstra** | `GraphAlgorithms.Dijkstra` | Optimal difficulty-progression path from entry move to target move (Level-Up) | $O((V+E)\log V)$ |
| **Bellman-Ford** | `GraphAlgorithms.BellmanFord` | Alternative shortest path with negative-weight edge support | $O(VE)$ |
| **Floyd-Warshall** | `GraphAlgorithms.FloydWarshall` | All-pairs shortest paths between exercises | $O(V^3)$ |
| **Kruskal / Prim MST** | `GraphAlgorithms` | Minimum spanning tree of exercise similarity network | $O(E \log E)$ |
| **Topological Sort** | `GraphAlgorithms.TopologicalSort` | Ordering exercise prerequisite chains (Kahn's algorithm) | $O(V + E)$ |
| **Kosaraju SCC** | `GraphAlgorithms.FindSCC` | Strongly connected exercise clusters | $O(V + E)$ |
| **Linear / Binary Search** | `SearchingAlgorithms` | Live search across unsorted and sorted exercise lists | Linear $O(N)$, Binary $O(\log N)$ |
| **QuickSelect / Median of Medians** | `SearchingAlgorithms` | $k$-th smallest/largest exercise by difficulty without full sort | Avg $O(N)$, BFPRT worst $O(N)$ |
| **Sorting (10 algorithms)** | `SortingAlgorithms` | Exercise library sorted by name, difficulty, duration; benchmarked in Performance Lab | $O(N^2)$ elementary, $O(N \log N)$ advanced |
| **Counting / Radix Sort** | `SortingAlgorithms` | Integer-keyed sort on difficulty ratings and durations | $O(N + k)$ |
| **Karatsuba Multiplication** | `MathAlgorithms.Karatsuba` | Divide-and-conquer large-integer multiplication vs grade-school baseline | $O(N^{1.585})$ vs $O(N^2)$ |
| **Recursive Overload** | `PlanAdaptationService` | Progressive overload scaling: $W(n) = W(n{-}1) \times (1 + r) + b$ | $O(n)$ |
| **Linear Regression (AI)** | `linearRegression()` in web JS | Trend classifier for the AI Feedback page — slope + R² from weekly session data | $O(N)$ |

---

## Application Screens

### 1 — Welcome & Profile Setup
Five-step wizard: name and age, body metrics (height, weight, instant BMI + category), current activity baseline, fitness goal (Build Muscle / Lose Weight / Stay Fit / Boost Cardio), and equipment + joint limitation checkboxes. Mifflin-St Jeor TDEE formula calculated inline.

### 2 — Dashboard
Hero card showing **today's actual calendar day** workout (resolved from `new Date().getDay()` mapped to plan days), session progress bar, streak counter, goal and BMI badge, rotating coaching tips, and quick-launch shortcuts.

### 3 — Weekly Plan
Seven-day colour-coded grid (Strength = Blue, Cardio = Orange, Mixed = Purple, Rest = Gray). Each day is expandable showing exercises with sets/reps, phase badge, and form cue. Supports:
- **Swap** — opens a full library modal with scored smart suggestions (same muscle group ranked first) plus search and filter. Replaces the selected exercise in-place preserving its phase.
- **Add Exercise** — browse and add from full library.
- **Remove** with per-session undo.
- **Undo / Redo** via hand-written LIFO stacks.
- **Save Plan**, **Adapt Next Week** (progressive overload), **Regenerate**.

### 4 — Guided Workout Session
Step-through player with phase badge, live rep/time countdown, rest-period timer, Next/Previous (doubly linked list), Skip, Remove hurting exercise, and Undo Remove. Completion screen evaluates session volume via the expression parser and captures a satisfaction rating.

### 5 — Exercise Library & Form Guides
52 built-in home exercises. Live name search, multi-criteria filtering (muscle group, equipment, type, difficulty range), and five sort modes mapped to real algorithms: QuickSort (Name A–Z), MergeSort (Difficulty ↑), HeapSort (Difficulty ↓), InsertionSort (Duration ↑), SelectionSort (Duration ↓). Full detail view with form instructions, variation links, and safety flags. Add / Edit / Delete custom exercises.

### 6 — Smart Substitutes & Level-Up Roadmap
**Substitutes tab** — `computeLocalSubstitutes()` scores every exercise by similarity (muscle group 40 pts, type 20, difficulty 15/8, equipment 10, impact 5), filters joint limitations, and returns a ranked list.  
**Level-Up tab** — Dijkstra computes the safest difficulty-step path between two exercises.  
Interactive canvas renders the exercise graph with highlighted active paths.

### 7 — Analytics & Progress
Metric cards (total sessions, total minutes, current streak, best streak) — all populated from real session logs, no dummy values. Weekly sessions bar chart and body-weight line chart (canvas). Full session history table with dates, ratings, and evaluated workload expressions. All charts adapt to the active colour theme.

### 8 — Saved Plans
Bookmarked plans table. Exact and range-based duration search executed directly on the BST. Reload or delete plans. Canvas renders live BST node hierarchy.

### 9 — AI Feedback & Insights
A dedicated page powered by a from-scratch AI analysis engine built on real session log data:

| AI Component | Algorithm | Output |
|:---|:---|:---|
| **Progress Trend Classifier** | Simple linear regression (`slope`, `intercept`, `R²`) over weekly session counts | Improving / Plateauing / Declining label + confidence % |
| **Fatigue Index** | Weighted sum of recent volume and "Too Hard" ratings over last 7 days | Score 0–100, state (Well Rested / Fatigued / Overtrained), recovery advice |
| **Volume Trend** | Linear regression over weekly total workload units | Growth rate per week, highest-volume week, R² |
| **Consistency Score** | Percentage of last 4 weeks that hit the user's target session count | % score + weeks-on-target breakdown |
| **Session Quality** | Distribution of ratings (Too Easy / Just Right / Too Hard) | Calibration label + intensity recommendation |
| **Next-Week Forecast** | Regression-based prediction using `slope × nextWeekIndex + intercept` | Predicted session count vs target |

#### FitBot — AI Workout Chatbot
An in-page chatbot with a natural language intent parser (tokenisation + keyword matching + slot filling — no external API):

```
"What is my trend?"        → Progress Trend analysis with slope and R²
"Am I overtraining?"       → Fatigue Index + recovery recommendation
"How many sessions last week?" → Counts from progress logs
"Predict next week"        → Regression-based forecast
"Show my top focus types"  → Frequency analysis of session plan names
"What is my BMI?"          → Profile + latest weight log
"Am I consistent?"         → Consistency score vs target
"Show ratings breakdown"   → TooEasy / JustRight / TooHard distribution
```

#### Demo Account
A pre-seeded analytics account with **10 weeks of realistic workout history** is available:

| Field | Value |
|:---|:---|
| Email | `ayeshaabdullah.analytics@gmail.com` |
| Password | `ayesha123` |
| Data | 34 sessions across 10 weeks, 4 days/week, weight logs showing gradual loss |

Log in with this account to see all AI cards and chatbot responses populated with real data.

---

## Colour Themes (Web Version)

The web app ships with **two switchable themes** applied via CSS custom properties:

| Theme | Mode | Accent | Background |
|:---|:---|:---|:---|
| **Neon Volt** | Dark | `#CCFF00` chartreuse + `#5B2EFF` electric purple | Near-black `#07070B` |
| **Raspberry Rose** | Light | `#D4155A` raspberry pink + `#0D9B98` teal | Milky white `#FAF7F8` |

Both themes propagate consistently across all nine screens, all modals, charts, form inputs, and the chatbot panel. The theme choice persists in `localStorage`.

---

## How to Run

### Desktop Application (Windows)
```bash
dotnet run --project HomeFitPlanner.UI
```

### Web Version
Open `HomeFitPlanner.Web/wwwroot/index.html` directly in any modern browser — no server or internet connection required. All data is stored in `localStorage`.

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
| AI Feedback page with linear regression + fatigue model | ✅ |
| NLP chatbot (FitBot) with intent parser | ✅ |
| Custom GDI+ graph, tree, and chart visualisations | ✅ |
| Safety & limitation rules (joint, age, equipment) | ✅ |
| Progressive overload + weekly adaptation | ✅ |
| Workload expression evaluator | ✅ |
| Performance Lab with empirical Big-O benchmarking | ✅ |
| Web version — 2 themes (dark Neon Volt + light Raspberry Rose) | ✅ |
| Real calendar day detection on dashboard | ✅ |
| Fully functional Swap modal with scored suggestions | ✅ |
| Pre-seeded demo account with 10-week analytics data | ✅ |
| Git version control with descriptive commits | ✅ |

---

*Developed by Institute of Data Science Students — UET Lahore, Session 2025–2029*
