using System;
using System.IO;
using System.Text;
using HomeFitPlanner.Core.Algorithms;
using HomeFitPlanner.Core.DataStructures.Matrices;
using HomeFitPlanner.Core.Models;

namespace HomeFitPlanner.Core.Services;

/// <summary>
/// Generates structured Formal Engineering & Fitness Reports (Week 5: Learn to write formal reports).
/// Combines user biometrics, 7-day JaggedArray workout plan, Weekly Muscle-Load CustomMatrix,
/// Mini Excel workload evaluation, graph curriculum metrics, and Big-O benchmark results.
/// </summary>
public static class FormalReportService
{
    public static string GenerateFormalReport(DataManager dm, BenchmarkService? bench = null)
    {
        bench ??= new BenchmarkService();
        var profile = dm.CurrentProfile;
        var plan = dm.CurrentPlan;

        var sb = new StringBuilder();
        sb.AppendLine("================================================================================");
        sb.AppendLine("   HOMEFIT PLANNER — FORMAL FITNESS & DSA ENGINEERING REPORT");
        sb.AppendLine("   University of Engineering and Technology Lahore | CSC-200 / CSC-200L");
        sb.AppendLine($"   Generated: {DateTime.Now:yyyy-MM-dd HH:mm:ss}");
        sb.AppendLine("================================================================================");
        sb.AppendLine();

        // 1. User Biometrics & Profile
        sb.AppendLine("1. EXECUTIVE PROFILE & METABOLIC ASSESSMENT");
        sb.AppendLine($"   Athlete Name       : {profile.Name}");
        sb.AppendLine($"   Age / Gender       : {profile.Age} yrs / {profile.Gender}");
        sb.AppendLine($"   Height / Weight    : {profile.HeightCm:F1} cm / {profile.WeightKg:F1} kg");
        sb.AppendLine($"   Calculated BMI     : {profile.CalculateBmi():F1} ({profile.GetBmiCategory()})");
        sb.AppendLine($"   Est. Daily Calories: {profile.CalculateDailyCalories()} kcal/day (Mifflin-St Jeor)");
        sb.AppendLine($"   Goal & Level       : {profile.Goal} | {profile.StartingLevel}");
        sb.AppendLine($"   Safety Filters     : Knees={profile.HasKneeLimitation}, Back={profile.HasBackLimitation}, Shoulders={profile.HasShoulderLimitation}, Wrists={profile.HasWristLimitation}");
        sb.AppendLine();

        // 2. Weekly Plan Summary
        sb.AppendLine("2. 7-DAY PERIODIZED WORKOUT SCHEDULE (JAGGED ARRAY & DEQUE)");
        if (plan != null)
        {
            sb.AppendLine($"   Plan Name: {plan.PlanName} | Target: {plan.TargetSessionMinutes}m x {plan.WorkoutDaysCount} days ({plan.TotalWeeklyMinutes}m total)");
            for (int d = 0; d < plan.Days.Count; d++)
            {
                var day = plan.Days[d];
                if (day.IsRestDay)
                {
                    sb.AppendLine($"   - {day.DayName,-9}: REST / ACTIVE RECOVERY");
                }
                else
                {
                    sb.AppendLine($"   - {day.DayName,-9}: {day.FocusDescription} ({day.Exercises.Count} exercises, {day.TotalMinutes}m)");
                }
            }
        }
        else
        {
            sb.AppendLine("   No active plan generated yet.");
        }
        sb.AppendLine();

        // 3. Matrix Manipulation: Weekly Muscle-Group Load Matrix
        sb.AppendLine("3. WEEKLY MUSCLE-LOAD MATRIX (7 DAYS x 8 MUSCLE GROUPS) & TRANSPOSE");
        var matrix = dm.BuildWeeklyMuscleLoadMatrix();
        string[] dayLabels = { "Mon", "Tue", "Wed", "Thu", "Fri", "Sat", "Sun" };
        string[] muscleLabels = { "Chest", "Back", "Legs", "Glutes", "Shldr", "Arms", "Core", "Full" };
        sb.AppendLine(matrix.ToFormattedString(dayLabels, muscleLabels));
        sb.AppendLine($"   Total Weekly Matrix Load: {dm.ComputeTotalMatrixVolume(matrix):F1} sets | Trace: {matrix.Trace():F1}");
        sb.AppendLine();

        // 4. Mini Excel Sheet Evaluation
        sb.AppendLine("4. MINI EXCEL SESSION WORKLOAD SPREADSHEET (EXPRESSION EVALUATOR)");
        var excel = new MiniExcelEngine(8, 6);
        excel.LoadFromWorkoutPlan(plan, 0);
        var eval = excel.EvaluateAll();
        for (int r = 0; r < excel.Rows; r++)
        {
            if (string.IsNullOrEmpty(eval[r, 0].DisplayValue)) continue;
            sb.AppendLine($"   {eval[r, 0].DisplayValue,-24} | {eval[r, 1].DisplayValue,-6} | {eval[r, 2].DisplayValue,-8} | {eval[r, 4].DisplayValue,-8} | {eval[r, 5].DisplayValue,-6}");
        }
        sb.AppendLine();

        // 5. Graph Curriculum & Tree Storage Metrics
        sb.AppendLine("5. DATA STRUCTURE & GRAPH TOPOLOGY TELEMETRY");
        var topo = GraphAlgorithms.TopologicalSort(dm.ExercisePrerequisiteDag);
        var mst = GraphAlgorithms.MinimumSpanningTreeKruskal(dm.ExerciseProgressionGraph);
        var sccs = GraphAlgorithms.FindStronglyConnectedComponents(dm.ExercisePrerequisiteDag);
        sb.AppendLine($"   Trees (Saved Plans): LinkedBST H={dm.SavedPlansBst.GetHeight()}, ArrayBST H={dm.SavedPlansArrayBst.GetHeight()}, AVL H={dm.SavedPlansAvl.GetHeight()}, RBTree H={dm.SavedPlansRbTree.GetHeight()}, SkipList Levels={dm.SavedPlansSkipList.HighestLevel}");
        sb.AppendLine($"   Graph (MST Kruskal): {mst.Edges.Count} edges, Total Progression Weight = {mst.TotalWeight:F1}");
        sb.AppendLine($"   Prerequisite DAG   : {topo.Order.Count} ordered nodes, Cycle={topo.HasCycle}, SCC Count={sccs.Count}");
        sb.AppendLine($"   Unmanaged Heap List: {dm.ExerciseTelemetryPointerList.Count} pointer nodes ({dm.ExerciseTelemetryPointerList.ActiveHeapBytes} bytes allocated)");
        sb.AppendLine();

        // 6. Empirical Benchmarks & Master Theorem
        sb.AppendLine("6. EMPIRICAL PERFORMANCE BENCHMARK (N = 500) & RECURRENCE ANALYSIS");
        var sortGroup = bench.RunSortingComparison(500);
        for (int i = 0; i < sortGroup.Items.Count; i++)
        {
            var item = sortGroup.Items[i];
            sb.AppendLine($"   - {item.AlgorithmName,-22}: {item.ElapsedMicroseconds,8:F1} us | {item.TheoreticalTimeComplexity,-14} | {item.Details}");
        }
        var mergeMaster = ComplexityAnalysis.AnalyzeRecurrence(2, 2, 1.0, 64);
        sb.AppendLine($"   Master Theorem (MergeSort): {mergeMaster.RecurrenceFormula} -> {mergeMaster.ThetaBound} (Case {mergeMaster.MasterCase})");
        sb.AppendLine("================================================================================");

        return sb.ToString();
    }

    public static string SaveReportToFile(DataManager dm, string reportContent, string? filename = null)
    {
        string reportsDir = Path.Combine(dm.DataDirectory, "Reports");
        Directory.CreateDirectory(reportsDir);
        string safeName = string.IsNullOrWhiteSpace(filename)
            ? $"HomeFit_Formal_Report_{DateTime.Now:yyyyMMdd_HHmmss}.txt"
            : filename;
        string path = Path.Combine(reportsDir, safeName);
        File.WriteAllText(path, reportContent);
        return path;
    }
}
