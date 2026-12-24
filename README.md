<div align="center">

```
╔══════════════════════════════════════════════════════════════════╗
║                                                                  ║
║        🏋️  H O M E F I T   P L A N N E R  🏋️                   ║
║                                                                  ║
║     Personalised Home Workout Planning · Built from Scratch      ║
║                                                                  ║
╚══════════════════════════════════════════════════════════════════╝
```

[![Tests](https://img.shields.io/badge/Tests-18%2F18%20Passed-brightgreen?style=for-the-badge&logo=checkmarx)](HomeFitPlanner.Tests/Program.cs)
[![.NET](https://img.shields.io/badge/.NET-8.0_%7C_10.0-512BD4?style=for-the-badge&logo=dotnet)](HomeFitPlanner.sln)
[![UI](https://img.shields.io/badge/Desktop-Windows%20Forms%20%2B%20GDI%2B-0078D4?style=for-the-badge&logo=windows)](HomeFitPlanner.UI/MainForm.cs)
[![Web](https://img.shields.io/badge/Web-HTML%20%2B%20Tailwind%20%2B%20JS-38BDF8?style=for-the-badge&logo=html5)](HomeFitPlanner.Web/wwwroot/index.html)
[![AI](https://img.shields.io/badge/AI-Regression%20%2B%20NLP%20Chatbot-9333EA?style=for-the-badge&logo=openai)](HomeFitPlanner.Web/wwwroot/index.html)
[![Status](https://img.shields.io/badge/Status-Complete-22C55E?style=for-the-badge)](HomeFitPlanner.sln)

<br/>

> **Institute of Data Science · University of Engineering and Technology (UET) Lahore**
> **Course:** CSC 200L — Data Structures & Algorithms · **Section B · Fall 2025**
> **Submitted to:** Mr. Muhammad Nazir

| Name | ID |
|:----:|:--:|
| Ayesha Abdullah | 2025-BDA-58 |
| Arooj Fatima | 2025-BDA-93 |
| Zainab Azhar | 2025-BDA-92 |
| Mozma Matloob | 2025-BDA-65 |

</div>

---

## ✦ What Is This?

**HomeFit Planner** generates, guides, and adapts personalised 7-day home workout plans — no gym, no equipment beyond a chair, no internet connection required.

The twist: **every data structure and algorithm is written entirely from scratch.** There is not a single `List<T>`, `Dictionary<K,V>`, `Stack<T>`, or `Queue<T>` from `System.Collections.Generic` anywhere in the core logic. Every structure exists because it solves a specific, real architectural problem in the app — not as a standalone exercise.

It ships as **two interfaces** that run the same engine:

| Interface | Description |
|:----------|:------------|
| 🖥️ **Windows Forms Desktop** | Full-featured app with GDI+ graph/tree/chart renderers, session player, analytics, and Performance Lab |
| 🌐 **Web App** (`wwwroot/index.html`) | Self-contained browser app — same feature set, two switchable colour themes, AI Feedback page, and FitBot chatbot |

---

## ✦ Project Structure

```
HomeFitPlanner/
│
├── HomeFitPlanner.sln
│
├── HomeFitPlanner.Core/               ← Class library: all DSA, models, services
│   ├── DataStructures/
│   │   ├── Arrays/                    CustomArray<T>, JaggedArray<T>, StringSanitizer
│   │   ├── LinkedLists/               Singly, Doubly, Circular
│   │   ├── Stacks/                    CustomStack<T>, UndoRedoManager<T>
│   │   ├── Queues/                    CustomQueue, CircularQueue, CustomDeque, PriorityQueue
│   │   ├── Heaps/                     MinHeap<T>, MaxHeap<T>
│   │   ├── Trees/                     BST, AVL, RedBlack, SkipList, Trie
│   │   ├── HashTables/                ChainingHashTable, OpenAddressingHashTable
│   │   └── Graphs/                    Adjacency-list Graph, DijkstraResult
│   │
│   ├── Algorithms/
│   │   ├── SortingAlgorithms.cs       Bubble · Insertion · Selection · Merge · Quick · Heap
│   │   │                              Counting · Radix
│   │   ├── SearchingAlgorithms.cs     Linear · Binary · QuickSelect · Median of Medians
│   │   ├── MathAlgorithms.cs          Grade-school vs Karatsuba large-integer multiplication
│   │   └── GraphAlgorithms.cs         BFS · DFS · Dijkstra · Bellman-Ford · Floyd-Warshall
│   │                                  Topological Sort · Kosaraju SCC · Kruskal MST · Prim MST
│   │
│   ├── Models/                        Exercise, WorkoutPlan, UserProfile, DayPlan, SessionLog…
│   └── Services/                      PlanGeneratorService, PlanAdaptationService,
│                                      ExpressionEvaluator, BenchmarkService, DataManager, AuthService
│
├── HomeFitPlanner.UI/                 ← Windows Forms application
│   ├── Controls/                      UITheme, GraphRenderer, TreeRenderer, ChartRenderer
│   └── Screens/                       9 screens (profile → dashboard → library → analytics)
│
├── HomeFitPlanner.Web/
│   └── wwwroot/index.html             ← Self-contained web version (no server needed)
│
└── HomeFitPlanner.Tests/
    └── Program.cs                     ← 18 automated test suites (console runner)
```

---

## ✦ DSA Implementation Matrix

Every structure below is hand-written. Each row maps the course topic → implementation → where it lives in the app → its complexity guarantee.

### Arrays & Strings

| Structure | File | Use in App | Complexity |
|:----------|:-----|:-----------|:----------:|
| `CustomArray<T>` — dynamic 1D array with geometric doubling | `Arrays/CustomArray.cs` | Exercise catalogue; filter results | Index `O(1)` · Append `O(1)` amortised |
| `JaggedArray<T>` — variable-row 2D array | `Arrays/JaggedArray.cs` | 7-day schedule grid where each day holds a different exercise count | Access `O(1)` |
| `StringSanitizer` — trim, compact, case-fold | `Arrays/StringSanitizer.cs` | Search box normalisation; username matching | `O(N)` |

### Linked Lists

| Structure | File | Use in App | Complexity |
|:----------|:-----|:-----------|:----------:|
| `SinglyLinkedList<T>` | `LinkedLists/SinglyLinkedList.cs` | Forward-only exercise chains; queue backing | Insert/delete head `O(1)` |
| `DoublyLinkedList<T>` | `LinkedLists/DoublyLinkedList.cs` | Guided workout player — Next / Previous, `O(1)` in-place removal when an exercise hurts | Insert/delete `O(1)` |
| `CircularLinkedList<T>` | `LinkedLists/CircularLinkedList.cs` | Repeating weekly cycle (`Tail.Next = Head`) | Wrap-around `O(1)` |

### Stacks & Expression Parsing

| Structure | File | Use in App | Complexity |
|:----------|:-----|:-----------|:----------:|
| `CustomStack<T>` | `Stacks/CustomStack.cs` | Foundation for all stack operations | Push/Pop `O(1)` |
| `UndoRedoManager<T>` | `Stacks/UndoRedoManager.cs` | Undo and Redo for plan swaps, adds, deletes — most recent edit reverses first | Push/Pop `O(1)` |
| `ExpressionEvaluator` | `Services/ExpressionEvaluator.cs` | Two-stack arithmetic parser for volume expressions like `(12×3) + (10×4)` | `O(N)` |

### Queues

| Structure | File | Use in App | Complexity |
|:----------|:-----|:-----------|:----------:|
| `CustomQueue<T>` | `Queues/CustomQueue.cs` | Ordered workout sequencing | Enqueue/Dequeue `O(1)` |
| `CircularQueue<T>` | `Queues/CircularQueue.cs` | Modulo ring-buffer for interval-set rotations | `O(1)` bounded |
| `CustomDeque<T>` | `Queues/CustomDeque.cs` | Insert warm-ups at front, cool-downs at back | Front/back ops `O(1)` |
| `PriorityQueue<T>` | `Queues/PriorityQueue.cs` | Schedule under-recovered muscle groups by priority | Insert/extract `O(log N)` |

### Heaps

| Structure | File | Use in App | Complexity |
|:----------|:-----|:-----------|:----------:|
| `MinHeap<T>` | `Heaps/MinHeap.cs` | Heap Sort backing; minimum element extraction | Insert/extract `O(log N)` |
| `MaxHeap<T>` | `Heaps/MaxHeap.cs` | Priority Queue backing; maximum priority root | Insert/extract `O(log N)` |

### Trees

| Structure | File | Use in App | Complexity |
|:----------|:-----|:-----------|:----------:|
| `BinarySearchTree<K,V>` | `Trees/BinarySearchTree.cs` | Saved plans indexed by duration; range queries `[min, max]` | Search `O(log N)` avg |
| `AvlTree<K,V>` | `Trees/AvlTree.cs` | Self-balancing saved plan store; LL, RR, LR, RL rotations — height ≤ 1.44 log₂N | Guaranteed `O(log N)` |
| `RedBlackTree<K,V>` | `Trees/RedBlackTree.cs` | Alternative balanced tree; empirical comparison vs AVL in Performance Lab | `O(log N)` |
| `SkipList<K,V>` | `Trees/SkipList.cs` | Probabilistic ordered structure for difficulty-keyed exercise lookup | `O(log N)` avg |
| `Trie` | `Trees/Trie.cs` | Prefix-based live username availability check and exercise autocomplete | Insert/lookup `O(L)` |

### Hash Tables

| Structure | File | Use in App | Complexity |
|:----------|:-----|:-----------|:----------:|
| `ChainingHashTable<K,V>` | `HashTables/ChainingHashTable.cs` | `O(1)` exercise lookup by name via DJB2 hash; linked bucket collision resolution | Avg `O(1)` |
| `OpenAddressingHashTable<K,V>` | `HashTables/OpenAddressingHashTable.cs` | Same lookup with linear/quadratic probing and tombstone deletions; collision comparison in Performance Lab | Avg `O(1)` |

### Graphs & Graph Algorithms

| Structure / Algorithm | File | Use in App | Complexity |
|:----------------------|:-----|:-----------|:----------:|
| `Graph<T>` — adjacency list | `Graphs/Graph.cs` | Exercise relationship network: nodes = exercises, edges = movement similarity | — |
| **BFS** | `Algorithms/GraphAlgorithms.cs` | Nearest valid substitutes for an exercise the user cannot perform | `O(V + E)` |
| **DFS** | `Algorithms/GraphAlgorithms.cs` | Connected exercise cluster exploration | `O(V + E)` |
| **Dijkstra** | `Algorithms/GraphAlgorithms.cs` | Optimal difficulty-progression path from entry move to target (Level-Up) | `O((V+E) log V)` |
| **Bellman-Ford** | `Algorithms/GraphAlgorithms.cs` | Alternative shortest path with negative-weight edge support | `O(VE)` |
| **Floyd-Warshall** | `Algorithms/GraphAlgorithms.cs` | All-pairs shortest paths between exercises | `O(V³)` |
| **Kruskal / Prim MST** | `Algorithms/GraphAlgorithms.cs` | Minimum spanning tree of exercise similarity network | `O(E log E)` |
| **Topological Sort** (Kahn's) | `Algorithms/GraphAlgorithms.cs` | Ordering exercise prerequisite chains | `O(V + E)` |
| **Kosaraju SCC** | `Algorithms/GraphAlgorithms.cs` | Strongly connected exercise clusters | `O(V + E)` |

### Sorting & Searching

| Algorithm | Mapped Sort in Library | Complexity |
|:----------|:----------------------|:----------:|
| **QuickSort** | Exercise name A → Z | `O(N log N)` avg |
| **MergeSort** | Difficulty ↑ | `O(N log N)` |
| **HeapSort** | Difficulty ↓ | `O(N log N)` |
| **InsertionSort** | Duration ↑ | `O(N²)` |
| **SelectionSort** | Duration ↓ | `O(N²)` |
| **BubbleSort**, **CountingSort**, **RadixSort** | Performance Lab benchmarks | Various |
| **Linear Search** | Unsorted name lookup | `O(N)` |
| **Binary Search** | Sorted difficulty lookup | `O(log N)` |
| **QuickSelect** / **Median of Medians** | k-th exercise by difficulty without full sort | Avg `O(N)` / Worst `O(N)` |

### Math & Recursion

| Algorithm | File | Purpose | Complexity |
|:----------|:-----|:--------|:----------:|
| **Karatsuba Multiplication** | `Algorithms/MathAlgorithms.cs` | Divide-and-conquer large-integer multiplication vs grade-school baseline | `O(N^1.585)` vs `O(N²)` |
| **Recursive Overload Scaling** | `Services/PlanAdaptationService.cs` | Progressive overload: `W(n) = W(n-1) × (1 + r) + b` | `O(n)` |
| **Linear Regression (AI)** | Web JS (`index.html`) | Trend classifier — slope + R² from weekly session data | `O(N)` |

---

## ✦ The Screens

There are **8 screens** in the desktop app. The web version shares all 8 and adds one more — **AI Feedback** — for a total of 9 navigable pages.

### `Screen 1` — Welcome & Profile Setup
A five-step onboarding wizard: name and age → body metrics with live BMI + Mifflin-St Jeor TDEE → activity baseline → fitness goal → equipment and joint limitation checkboxes. Users aged 50+ automatically lose high-impact moves and gain longer rest intervals. Ends with a summary card and instant plan generation.

### `Screen 2` — Dashboard
Hero card showing **today's actual calendar day** workout, session progress bar, streak counter, goal badge, BMI indicator, rotating coaching tips, and quick-launch shortcuts to all major sections. Rest days show an optional light walk reminder.

### `Screen 3` — Weekly Plan
Seven-day colour-coded grid:
`🔵 Strength` · `🟠 Cardio` · `🟣 Mixed` · `⬜ Rest`

Each day is expandable showing exercises with sets/reps/phase. Full customisation:
- **Swap** — scored smart suggestions (same muscle group ranked first) + search and filter
- **Add / Remove** — modify session volume on the fly
- **Undo / Redo** — powered by hand-written LIFO stacks
- **Save Plan** · **Adapt Next Week** (progressive overload) · **Regenerate**

### `Screen 4` — Guided Workout Session
Step-through player: phase badge (Warm-up / Main / Cool-down), live rep/time countdown, rest-period timer, Next / Previous (doubly linked list), Skip, Remove hurting exercise, Undo Remove. Completion screen evaluates session volume via the expression parser (e.g. `(10×3) + (12×3) = 66`) and captures a satisfaction rating.

### `Screen 5` — Exercise Library & Form Guides
52 built-in home exercises. Live name search, multi-criteria filtering (muscle group, equipment, type, difficulty range), and five sort modes mapped directly to real algorithms. Full detail view: form instructions, variation links, safety flags. Add / Edit / Delete custom exercises.

### `Screen 6` — Smart Substitutes & Level-Up Roadmap
**Substitutes** — `computeLocalSubstitutes()` scores every exercise by similarity (muscle 40 pts · type 20 · difficulty 15/8 · equipment 10 · impact 5), filters joint limitations, returns a ranked list via BFS.

**Level-Up** — Dijkstra computes the safest difficulty-step path between two exercises (e.g. Wall Push-up → Incline Push-up → Knee Push-up → Standard Push-up).

Interactive GDI+ canvas (desktop) / canvas element (web) renders the exercise graph with highlighted active paths.

### `Screen 7` — Analytics & Progress
Four live metric cards: total workouts completed, minutes trained, current streak, best streak — all pulled from real session logs, no dummy values. Two custom-rendered charts: weekly sessions bar chart and body-weight trend line chart. Full session history table with dates, ratings, workload expressions, and a Log Weekly Weight dialog that recalculates BMI on save.

### `Screen 8` — Saved Plans
Bookmarked plans table with plan name, goal, days, and session length. Exact duration lookup and range query `[min, max]` both run directly on the hand-written BST. Reload any saved plan as the active weekly schedule or delete it. Live GDI+ canvas renders the actual BST/AVL node hierarchy, branch links, keys, heights, and balance factors — toggled via radio button.

### `Screen 9` — AI Feedback & FitBot *(web version)*
A dedicated page on the web app powered entirely by real session log data — no external API, no dummy values. See the [AI Feedback & FitBot](#-ai-feedback--fitbot-web-version) section below for the full breakdown.

---

## ✦ AI Feedback & FitBot (Web Version)

A dedicated AI page built entirely from real session log data — no external API, no dummy values.

### Analysis Engine

| Component | Algorithm | Output |
|:----------|:----------|:-------|
| **Progress Trend** | Linear regression (slope, intercept, R²) over weekly session counts | Improving / Plateauing / Declining + confidence % |
| **Fatigue Index** | Weighted sum of recent volume and "Too Hard" ratings over 7 days | Score 0–100 · Well Rested / Fatigued / Overtrained + recovery advice |
| **Volume Trend** | Linear regression over weekly workload units | Growth rate per week · highest-volume week · R² |
| **Consistency Score** | % of last 4 weeks hitting target session count | Score + weeks-on-target breakdown |
| **Session Quality** | Distribution of Too Easy / Just Right / Too Hard ratings | Calibration label + intensity recommendation |
| **Next-Week Forecast** | `slope × nextWeekIndex + intercept` | Predicted count vs target |

### FitBot — NLP Workout Chatbot

Built with tokenisation + keyword matching + slot filling. No external API.

```
"What is my trend?"          → Progress Trend analysis with slope and R²
"Am I overtraining?"         → Fatigue Index + recovery recommendation
"How many sessions last week?" → Counts from progress logs
"Predict next week"          → Regression-based forecast
"Show my top focus types"    → Frequency analysis of session plan names
"What is my BMI?"            → Profile + latest weight log
"Am I consistent?"           → Consistency score vs target
"Show ratings breakdown"     → TooEasy / JustRight / TooHard distribution
```

### Demo Account (Pre-seeded Analytics)

| Field | Value |
|:------|:------|
| Email | `ayeshaabdullah.analytics@gmail.com` |
| Password | `ayesha123` |
| Data | 34 sessions across 10 weeks · 4 days/week · weight logs showing gradual loss |

Log in with this account to see every AI card and chatbot response fully populated.

---

## ✦ Colour Themes (Web Version)

| Theme | Mode | Primary Accent | Background |
|:------|:----:|:--------------|:----------:|
| ⚡ **Neon Volt** | Dark | `#CCFF00` chartreuse · `#5B2EFF` electric purple | `#07070B` near-black |
| 🌸 **Raspberry Rose** | Light | `#D4155A` raspberry pink · `#0D9B98` teal | `#FAF7F8` milky white |

Both themes propagate across all nine screens, all modals, charts, form inputs, and the chatbot panel. Choice persists in `localStorage`.

---

## ✦ How to Run

### Desktop App (Windows)
```bash
dotnet run --project HomeFitPlanner.UI
```

### Web Version
```
Open HomeFitPlanner.Web/wwwroot/index.html in any modern browser.
No server or internet connection required. All data stored in localStorage.
```

### Automated Test Suite
```bash
dotnet run --project HomeFitPlanner.Tests --framework net10.0
```

Expected output:
```
════════════════════════════════════════════════════════════════════════
   HomeFit Planner · DSA Verification Test Suite
════════════════════════════════════════════════════════════════════════
 1. Custom Dynamic Array                                          [PASS]
 2. Jagged Array (Weekly Schedule Rows)                          [PASS]
 3. String Sanitizer                                             [PASS]
 4. Singly Linked List                                           [PASS]
 5. Doubly Linked List (Session Navigation & Reverse)            [PASS]
 6. Circular Linked List (Repeating Weekly Schedule)             [PASS]
 7. Custom LIFO Stack & Undo/Redo Manager                        [PASS]
 8. Stack Expression Evaluator (Workload Formulas)               [PASS]
 9. Queues: Linear, Circular, Deque, Priority                    [PASS]
10. Binary Search Tree & Range Queries                           [PASS]
11. Self-Balancing AVL Tree (Rotations & Height)                 [PASS]
12. Hash Tables: Chaining vs Open Addressing                     [PASS]
13. Sorting Algorithms (Bubble → Quick → Heap)                   [PASS]
14. Searching Algorithms (Linear & Binary)                       [PASS]
15. Large Integer Multiplication (Grade-School vs Karatsuba)     [PASS]
16. Graph Algorithms: BFS Substitutes, DFS, Dijkstra Level-Up    [PASS]
17. Section 9 Worked Example: Knee Limitation Plan Generation    [PASS]
18. Section 6.6 Plan Adaptation Rules (Table 3)                  [PASS]
════════════════════════════════════════════════════════════════════════
   ALL 18 / 18 PASSED  ·  0 Failures
════════════════════════════════════════════════════════════════════════
```

---

## ✦ Compliance Checklist

| Requirement | Status |
|:------------|:------:|
| Language: C# (.NET 8.0 / 10.0) | ✅ |
| Zero built-in collections in core logic | ✅ |
| All DSA topics from course Table 8 implemented | ✅ |
| 8 desktop screens + AI Feedback screen on web (9 total) | ✅ |
| AI Feedback page with linear regression + fatigue model | ✅ |
| FitBot NLP chatbot with intent parser | ✅ |
| Custom GDI+ graph, tree, and chart visualisations | ✅ |
| Safety & limitation rules (joint, age, equipment) | ✅ |
| Progressive overload + weekly adaptation | ✅ |
| Workload expression evaluator | ✅ |
| Web version — 2 themes (Neon Volt + Raspberry Rose) | ✅ |
| Real calendar day detection on dashboard | ✅ |
| Swap modal with scored smart suggestions | ✅ |
| Pre-seeded demo account with 10-week analytics data | ✅ |
| Git version control with descriptive commits | ✅ |

---

<div align="center">

*Developed by Institute of Data Science Students — UET Lahore, Class of 2025–2029*

</div>
