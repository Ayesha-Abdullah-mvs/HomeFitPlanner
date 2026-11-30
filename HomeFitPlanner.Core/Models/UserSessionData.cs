using System;
using System.Collections.Generic;

namespace HomeFitPlanner.Core.Models;

/// <summary>
/// Serializable snapshot of a user's runtime data saved to disk.
/// One JSON file per registered account under Data/Users/.
/// Uses plain List&lt;T&gt; instead of CustomArray&lt;T&gt; so that System.Text.Json can
/// round-trip the data without a custom converter.
/// </summary>
public class UserSessionData
{
    public UserProfile Profile { get; set; } = new();
    public SerializablePlan? CurrentPlan { get; set; }
    public List<WorkoutSessionLog> SessionLogs { get; set; } = new();
    public List<WeightLogEntry> WeightLogs { get; set; } = new();
    public List<SavedPlanEntry> SavedPlans { get; set; } = new();
}

/// <summary>
/// List-based mirror of WorkoutPlan for JSON serialization.
/// </summary>
public class SerializablePlan
{
    public string Id { get; set; } = Guid.NewGuid().ToString("N");
    public string PlanName { get; set; } = "Weekly Plan";
    public GoalType Goal { get; set; }
    public FitnessLevel FitnessLevel { get; set; }
    public DateTime CreatedDate { get; set; } = DateTime.Now;
    public int TargetSessionMinutes { get; set; } = 30;
    public int WorkoutDaysCount { get; set; } = 3;
    public List<SerializableDayPlan> Days { get; set; } = new();
}

/// <summary>
/// List-based mirror of DayPlan for JSON serialization.
/// </summary>
public class SerializableDayPlan
{
    public int DayIndex { get; set; }
    public string DayName { get; set; } = "Monday";
    public DayFocusType FocusType { get; set; }
    public string FocusDescription { get; set; } = string.Empty;
    public int TotalMinutes { get; set; }
    public bool IsRestDay { get; set; }
    public bool IsCompleted { get; set; }
    public List<WorkoutExercise> Exercises { get; set; } = new();
}

/// <summary>
/// Lightweight entry for a saved plan stored in the session file.
/// </summary>
public class SavedPlanEntry
{
    public string Id { get; set; } = string.Empty;
    public string PlanName { get; set; } = string.Empty;
    public GoalType Goal { get; set; }
    public FitnessLevel FitnessLevel { get; set; }
    public int TargetSessionMinutes { get; set; }
    public int WorkoutDaysCount { get; set; }
}
