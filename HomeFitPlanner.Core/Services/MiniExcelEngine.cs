using System;
using System.Globalization;
using System.Text;
using HomeFitPlanner.Core.DataStructures.Arrays;
using HomeFitPlanner.Core.DataStructures.Matrices;
using HomeFitPlanner.Core.Models;

namespace HomeFitPlanner.Core.Services;

public class SpreadsheetCellView
{
    public string Address { get; set; } = string.Empty;
    public int Row { get; set; }
    public int Col { get; set; }
    public string RawFormula { get; set; } = string.Empty;
    public string DisplayValue { get; set; } = string.Empty;
    public double? NumericValue { get; set; }
    public bool IsFormula => RawFormula.StartsWith("=");
}

/// <summary>
/// Mini Excel spreadsheet engine powered by ExpressionEvaluator.
/// Supports cell references (A1..F12), range functions (SUM, AVG, MIN, MAX, COUNT),
/// arithmetic formulas (=B2*C2), DFS cycle detection, and live workout plan binding.
/// </summary>
public class MiniExcelEngine
{
    private readonly string[,] _rawCells;

    public int Rows { get; }
    public int Cols { get; }

    public MiniExcelEngine(int rows = 12, int cols = 6)
    {
        Rows = Math.Clamp(rows, 4, 26);
        Cols = Math.Clamp(cols, 4, 12);
        _rawCells = new string[Rows, Cols];
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                _rawCells[r, c] = string.Empty;
    }

    public static string GetColumnName(int col) => ((char)('A' + col)).ToString();
    public static string GetAddress(int row, int col) => $"{GetColumnName(col)}{row + 1}";

    public static bool TryParseAddress(string addr, out int row, out int col)
    {
        row = -1;
        col = -1;
        if (string.IsNullOrWhiteSpace(addr) || addr.Length < 2) return false;
        string clean = StringSanitizer.ManualTrim(addr).ToUpperInvariant();
        if (clean[0] < 'A' || clean[0] > 'Z') return false;
        col = clean[0] - 'A';
        if (!int.TryParse(clean.Substring(1), out int r1)) return false;
        row = r1 - 1;
        return row >= 0 && col >= 0;
    }

    public void SetCell(int row, int col, string? rawValue)
    {
        if (row < 0 || row >= Rows || col < 0 || col >= Cols) return;
        _rawCells[row, col] = rawValue ?? string.Empty;
    }

    public void SetCell(string address, string? rawValue)
    {
        if (TryParseAddress(address, out int r, out int c))
            SetCell(r, c, rawValue);
    }

    public string GetRawCell(int row, int col)
    {
        if (row < 0 || row >= Rows || col < 0 || col >= Cols) return string.Empty;
        return _rawCells[row, col];
    }

    public SpreadsheetCellView EvaluateCell(int row, int col)
    {
        var visiting = new CustomArray<string>();
        return EvaluateCellInternal(row, col, visiting);
    }

    public SpreadsheetCellView[,] EvaluateAll()
    {
        var grid = new SpreadsheetCellView[Rows, Cols];
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                grid[r, c] = EvaluateCell(r, c);
            }
        }
        return grid;
    }

    private SpreadsheetCellView EvaluateCellInternal(int row, int col, CustomArray<string> visiting)
    {
        string addr = GetAddress(row, col);
        string raw = GetRawCell(row, col);
        var view = new SpreadsheetCellView
        {
            Address = addr,
            Row = row,
            Col = col,
            RawFormula = raw
        };

        if (string.IsNullOrWhiteSpace(raw))
        {
            view.DisplayValue = "";
            return view;
        }

        if (!raw.StartsWith("="))
        {
            if (double.TryParse(raw, NumberStyles.Any, CultureInfo.InvariantCulture, out double num))
            {
                view.NumericValue = num;
                view.DisplayValue = Math.Abs(num - Math.Round(num)) < 1e-6 ? ((long)Math.Round(num)).ToString() : num.ToString("0.##", CultureInfo.InvariantCulture);
            }
            else
            {
                view.DisplayValue = raw;
            }
            return view;
        }

        if (visiting.Contains(addr))
        {
            view.DisplayValue = "#CYCLE!";
            return view;
        }

        visiting.Add(addr);
        try
        {
            string expr = raw.Substring(1).Trim();
            expr = ExpandRangeFunctions(expr, visiting);
            expr = ExpandCellReferences(expr, visiting);
            double result = ExpressionEvaluator.Evaluate(expr);
            view.NumericValue = result;
            view.DisplayValue = Math.Abs(result - Math.Round(result)) < 1e-6
                ? ((long)Math.Round(result)).ToString()
                : result.ToString("0.##", CultureInfo.InvariantCulture);
        }
        catch
        {
            view.DisplayValue = "#ERR!";
        }
        finally
        {
            visiting.Remove(addr);
        }

        return view;
    }

    private string ExpandRangeFunctions(string expr, CustomArray<string> visiting)
    {
        string[] funcs = { "SUM(", "AVG(", "MIN(", "MAX(", "COUNT(" };
        string current = expr;

        bool changed = true;
        while (changed)
        {
            changed = false;
            string upper = current.ToUpperInvariant();
            foreach (var fn in funcs)
            {
                int idx = upper.IndexOf(fn, StringComparison.Ordinal);
                if (idx < 0) continue;

                int openIdx = idx + fn.Length - 1;
                int closeIdx = current.IndexOf(')', openIdx);
                if (closeIdx <= openIdx) continue;

                string arg = current.Substring(openIdx + 1, closeIdx - openIdx - 1).Trim();
                double val = EvaluateAggregate(fn.TrimEnd('('), arg, visiting);
                current = current.Substring(0, idx) + val.ToString(CultureInfo.InvariantCulture) + current.Substring(closeIdx + 1);
                changed = true;
                break;
            }
        }
        return current;
    }

    private double EvaluateAggregate(string funcName, string rangeArg, CustomArray<string> visiting)
    {
        string[] parts = StringSanitizer.ManualSplit(rangeArg, ':');
        if (parts.Length != 2) return 0;
        if (!TryParseAddress(parts[0], out int r1, out int c1)) return 0;
        if (!TryParseAddress(parts[1], out int r2, out int c2)) return 0;

        int minR = Math.Max(0, Math.Min(r1, r2));
        int maxR = Math.Min(Rows - 1, Math.Max(r1, r2));
        int minC = Math.Max(0, Math.Min(c1, c2));
        int maxC = Math.Min(Cols - 1, Math.Max(c1, c2));

        double sum = 0;
        double min = double.PositiveInfinity;
        double max = double.NegativeInfinity;
        int count = 0;

        for (int r = minR; r <= maxR; r++)
        {
            for (int c = minC; c <= maxC; c++)
            {
                var cell = EvaluateCellInternal(r, c, visiting);
                if (cell.NumericValue.HasValue)
                {
                    double v = cell.NumericValue.Value;
                    sum += v;
                    if (v < min) min = v;
                    if (v > max) max = v;
                    count++;
                }
            }
        }

        return funcName switch
        {
            "SUM" => sum,
            "AVG" => count > 0 ? sum / count : 0,
            "MIN" => count > 0 ? min : 0,
            "MAX" => count > 0 ? max : 0,
            "COUNT" => count,
            _ => 0
        };
    }

    private string ExpandCellReferences(string expr, CustomArray<string> visiting)
    {
        var sb = new StringBuilder();
        int i = 0;
        while (i < expr.Length)
        {
            char c = expr[i];
            if (char.IsLetter(c) && i + 1 < expr.Length && char.IsDigit(expr[i + 1]))
            {
                int start = i;
                i++;
                while (i < expr.Length && char.IsDigit(expr[i])) i++;
                string token = expr.Substring(start, i - start);
                if (TryParseAddress(token, out int r, out int col) && r < Rows && col < Cols)
                {
                    var cell = EvaluateCellInternal(r, col, visiting);
                    sb.Append((cell.NumericValue ?? 0).ToString(CultureInfo.InvariantCulture));
                }
                else
                {
                    sb.Append('0');
                }
            }
            else
            {
                sb.Append(c);
                i++;
            }
        }
        return sb.ToString();
    }

    public void LoadFromWorkoutPlan(WorkoutPlan? plan, int dayIndex = 0)
    {
        for (int r = 0; r < Rows; r++)
            for (int c = 0; c < Cols; c++)
                _rawCells[r, c] = string.Empty;

        SetCell(0, 0, "Exercise");
        SetCell(0, 1, "Sets");
        SetCell(0, 2, "Reps/Sec");
        SetCell(0, 3, "Rest(s)");
        SetCell(0, 4, "Volume");
        SetCell(0, 5, "Est.Mins");

        if (plan == null || plan.Days.Count == 0) return;
        int targetDay = Math.Clamp(dayIndex, 0, plan.Days.Count - 1);
        var day = plan.Days[targetDay];
        if (day.IsRestDay || day.Exercises.Count == 0)
        {
            for (int d = 0; d < plan.Days.Count; d++)
            {
                if (!plan.Days[d].IsRestDay && plan.Days[d].Exercises.Count > 0)
                {
                    day = plan.Days[d];
                    break;
                }
            }
        }

        int lastExRow = 1;
        int maxDataRows = Math.Min(day.Exercises.Count, Rows - 2);
        for (int i = 0; i < maxDataRows; i++)
        {
            var ex = day.Exercises[i];
            int row = i + 1;
            lastExRow = row + 1;
            SetCell(row, 0, ex.ExerciseName);
            SetCell(row, 1, ex.Sets.ToString());
            SetCell(row, 2, (ex.IsTimed ? ex.Seconds : ex.Reps).ToString());
            SetCell(row, 3, ex.RestSeconds.ToString());
            SetCell(row, 4, $"=B{row + 1}*C{row + 1}");
            SetCell(row, 5, ex.EstimatedMinutes.ToString());
        }

        int totalRow = Math.Min(Rows - 1, maxDataRows + 1);
        if (maxDataRows > 0)
        {
            SetCell(totalRow, 0, "TOTAL / AVG");
            SetCell(totalRow, 1, $"=SUM(B2:B{lastExRow})");
            SetCell(totalRow, 2, $"=AVG(C2:C{lastExRow})");
            SetCell(totalRow, 3, $"=AVG(D2:D{lastExRow})");
            SetCell(totalRow, 4, $"=SUM(E2:E{lastExRow})");
            SetCell(totalRow, 5, $"=SUM(F2:F{lastExRow})");
        }
    }

    public CustomMatrix ToNumericMatrix()
    {
        var matrix = new CustomMatrix(Rows, Cols);
        var grid = EvaluateAll();
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                matrix[r, c] = grid[r, c].NumericValue ?? 0.0;
            }
        }
        return matrix;
    }
}
