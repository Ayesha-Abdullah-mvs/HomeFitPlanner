using System;
using HomeFitPlanner.Core.DataStructures.Arrays;

namespace HomeFitPlanner.Core.Algorithms;

public class RecursionTreeLevel
{
    public int Level { get; set; }
    public long NodeCount { get; set; }
    public double SubproblemSize { get; set; }
    public double WorkPerNode { get; set; }
    public double TotalLevelWork { get; set; }
}

public class RecurrenceAnalysisResult
{
    public string RecurrenceFormula { get; set; } = string.Empty;
    public int MasterCase { get; set; }
    public string CriticalExponent { get; set; } = string.Empty;
    public string ThetaBound { get; set; } = string.Empty;
    public string MasterTheoremExplanation { get; set; } = string.Empty;
    public string SubstitutionVerification { get; set; } = string.Empty;
    public CustomArray<RecursionTreeLevel> TreeLevels { get; set; } = new();
    public double TotalTreeWorkAtN { get; set; }
}

public class AsymptoticComplexityEntry
{
    public string Algorithm { get; set; } = string.Empty;
    public string BestOmega { get; set; } = string.Empty;
    public string AverageTheta { get; set; } = string.Empty;
    public string WorstBigO { get; set; } = string.Empty;
    public string Space { get; set; } = string.Empty;
    public string Recurrence { get; set; } = string.Empty;
    public string Notes { get; set; } = string.Empty;
}

/// <summary>
/// Implements asymptotic complexity analysis tools:
/// 1) Master Theorem solver for T(n) = a * T(n/b) + Theta(n^d * log^k(n))
/// 2) Recursion Tree Method level-by-level work decomposition
/// 3) Substitution Method inductive bound verification
/// 4) Asymptotic bounds catalog (Big-O, Omega, Theta) and comparison-sort Omega(n log n) lower bound.
/// </summary>
public static class ComplexityAnalysis
{
    public static RecurrenceAnalysisResult AnalyzeRecurrence(int a, int b, double d, int sampleN = 64)
    {
        if (a < 1) throw new ArgumentOutOfRangeException(nameof(a), "Subproblems count 'a' must be >= 1.");
        if (b <= 1) throw new ArgumentOutOfRangeException(nameof(b), "Division factor 'b' must be > 1.");
        if (d < 0) throw new ArgumentOutOfRangeException(nameof(d), "Exponent 'd' must be >= 0.");

        double logba = Math.Log(a, b);
        var result = new RecurrenceAnalysisResult
        {
            RecurrenceFormula = $"T(n) = {a}T(n/{b}) + Θ(n^{d:0.##})",
            CriticalExponent = $"log_{b}({a}) = {logba:F3}"
        };

        const double eps = 1e-6;
        if (logba > d + eps)
        {
            result.MasterCase = 1;
            result.ThetaBound = Math.Abs(logba - Math.Round(logba)) < 1e-4
                ? $"Θ(n^{(int)Math.Round(logba)})"
                : $"Θ(n^{logba:F3})";
            result.MasterTheoremExplanation =
                $"Case 1 (Leaf-heavy): f(n) = O(n^{logba:F3} - ε) since d={d:0.##} < log_b(a)={logba:F3}. Total work is dominated by the leaves.";
        }
        else if (Math.Abs(logba - d) <= eps)
        {
            result.MasterCase = 2;
            string nPart = d == 0 ? "" : (Math.Abs(d - 1.0) < 1e-6 ? "n " : $"n^{d:0.##} ");
            result.ThetaBound = $"Θ({nPart}log n)".Trim();
            result.MasterTheoremExplanation =
                $"Case 2 (Balanced): f(n) = Θ(n^log_b(a)) since d={d:0.##} == log_b(a)={logba:F3}. Each level of the recursion tree performs equal work.";
        }
        else
        {
            result.MasterCase = 3;
            result.ThetaBound = Math.Abs(d - 1.0) < 1e-6 ? "Θ(n)" : $"Θ(n^{d:0.##})";
            result.MasterTheoremExplanation =
                $"Case 3 (Root-heavy): f(n) = Ω(n^{logba:F3} + ε) since d={d:0.##} > log_b(a)={logba:F3} and regularity condition a*f(n/b) <= c*f(n) holds for c = {a / Math.Pow(b, d):F3} < 1.";
        }

        // Build Recursion Tree up to log_b(sampleN)
        int maxDepth = Math.Max(1, (int)Math.Floor(Math.Log(sampleN, b)));
        double totalWork = 0;
        for (int level = 0; level <= maxDepth; level++)
        {
            long nodes = (long)Math.Pow(a, level);
            double subSize = sampleN / Math.Pow(b, level);
            double workPerNode = subSize <= 1.0 ? 1.0 : Math.Pow(subSize, d);
            double levelWork = nodes * workPerNode;
            totalWork += levelWork;

            result.TreeLevels.Add(new RecursionTreeLevel
            {
                Level = level,
                NodeCount = nodes,
                SubproblemSize = Math.Round(subSize, 2),
                WorkPerNode = Math.Round(workPerNode, 2),
                TotalLevelWork = Math.Round(levelWork, 2)
            });
        }
        result.TotalTreeWorkAtN = Math.Round(totalWork, 2);

        // Substitution Method empirical inductive verification
        double predictedAsymptotic = result.MasterCase switch
        {
            1 => Math.Pow(sampleN, logba),
            2 => Math.Pow(sampleN, d) * Math.Log(sampleN, b),
            _ => Math.Pow(sampleN, d)
        };
        double impliedConstantC = predictedAsymptotic > 0 ? totalWork / predictedAsymptotic : 1.0;
        bool holdsInductively = VerifySubstitutionBound(a, b, d, impliedConstantC * 1.25, result.MasterCase, logba, sampleN);

        result.SubstitutionVerification =
            $"Assume T(k) <= c·g(k) for k < n. With c = {impliedConstantC * 1.25:F2}, inductive step T(n) = {a}T(n/{b}) + n^{d:0.##} <= c·g(n) verified up to n={sampleN}: {(holdsInductively ? "HOLDS" : "CHECK CONSTANT")}.";

        return result;
    }

    private static bool VerifySubstitutionBound(int a, int b, double d, double c, int masterCase, double logba, int maxN)
    {
        double EvalG(int n) => masterCase switch
        {
            1 => Math.Max(1.0, Math.Pow(n, logba)),
            2 => Math.Max(1.0, Math.Pow(n, d) * Math.Max(1.0, Math.Log(n, b))),
            _ => Math.Max(1.0, Math.Pow(n, d))
        };

        for (int n = b; n <= maxN; n *= b)
        {
            int sub = Math.Max(1, n / b);
            double rhs = a * (c * EvalG(sub)) + Math.Pow(n, d);
            double bound = c * EvalG(n);
            if (rhs > bound * 1.05) return false;
        }
        return true;
    }

    public static CustomArray<AsymptoticComplexityEntry> GetSyllabusComplexityCatalog()
    {
        var list = new CustomArray<AsymptoticComplexityEntry>();
        list.Add(new AsymptoticComplexityEntry
        {
            Algorithm = "Insertion Sort",
            BestOmega = "Ω(N)",
            AverageTheta = "Θ(N²)",
            WorstBigO = "O(N²)",
            Space = "O(1)",
            Recurrence = "T(n) = T(n-1) + O(n)",
            Notes = "Adaptive; linear on nearly sorted data."
        });
        list.Add(new AsymptoticComplexityEntry
        {
            Algorithm = "Merge Sort",
            BestOmega = "Ω(N log N)",
            AverageTheta = "Θ(N log N)",
            WorstBigO = "O(N log N)",
            Space = "O(N)",
            Recurrence = "T(n) = 2T(n/2) + Θ(n)",
            Notes = "Stable, deterministic O(N log N) via Master Theorem Case 2; needs O(N) auxiliary buffer."
        });
        list.Add(new AsymptoticComplexityEntry
        {
            Algorithm = "Quick Sort",
            BestOmega = "Ω(N log N)",
            AverageTheta = "Θ(N log N)",
            WorstBigO = "O(N²)",
            Space = "O(log N)",
            Recurrence = "T(n) = 2T(n/2) + Θ(n) avg",
            Notes = "In-place & cache-friendly vs Merge Sort; median-of-three mitigates worst-case pivot."
        });
        list.Add(new AsymptoticComplexityEntry
        {
            Algorithm = "Counting / Radix Sort",
            BestOmega = "Ω(N + K)",
            AverageTheta = "Θ(d(N + b))",
            WorstBigO = "O(d(N + b))",
            Space = "O(N + b)",
            Recurrence = "Non-comparison",
            Notes = "Breaks the Ω(N log N) decision-tree comparison lower bound using digit/key bucketing."
        });
        list.Add(new AsymptoticComplexityEntry
        {
            Algorithm = "QuickSelect / BFPRT Select",
            BestOmega = "Ω(N)",
            AverageTheta = "Θ(N)",
            WorstBigO = "O(N) (BFPRT)",
            Space = "O(1) / O(log N)",
            Recurrence = "T(n) = T(n/2) + Θ(n)",
            Notes = "Master Theorem Case 3 yields linear time for Kth smallest/largest element."
        });
        list.Add(new AsymptoticComplexityEntry
        {
            Algorithm = "Karatsuba Multiplication",
            BestOmega = "Ω(N^1.585)",
            AverageTheta = "Θ(N^1.585)",
            WorstBigO = "O(N^1.585)",
            Space = "O(N log N)",
            Recurrence = "T(n) = 3T(n/2) + Θ(n)",
            Notes = "Master Theorem Case 1: log_2(3) ≈ 1.585 beats grade-school O(N²)."
        });
        list.Add(new AsymptoticComplexityEntry
        {
            Algorithm = "Binary Search / AVL / RB-Tree / Skip List",
            BestOmega = "Ω(1)",
            AverageTheta = "Θ(log N)",
            WorstBigO = "O(log N)",
            Space = "O(1) / O(N)",
            Recurrence = "T(n) = T(n/2) + Θ(1)",
            Notes = "Master Theorem Case 2 (a=1, b=2, d=0) yields Θ(log N)."
        });
        return list;
    }
}
