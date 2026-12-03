using System;
using System.Text;

namespace HomeFitPlanner.Core.DataStructures.Matrices;

/// <summary>
/// Hand-written 2D mathematical Matrix ADT supporting addition, subtraction,
/// scalar/matrix multiplication, transpose, trace, row/col aggregations,
/// weekly muscle-load grids, and graph adjacency matrices.
/// </summary>
public class CustomMatrix
{
    private readonly double[,] _data;

    public int Rows { get; }
    public int Cols { get; }

    public CustomMatrix(int rows, int cols)
    {
        if (rows <= 0 || cols <= 0)
            throw new ArgumentOutOfRangeException(nameof(rows), "Matrix dimensions must be positive.");

        Rows = rows;
        Cols = cols;
        _data = new double[rows, cols];
    }

    public CustomMatrix(double[,] initialData)
    {
        if (initialData == null) throw new ArgumentNullException(nameof(initialData));
        Rows = initialData.GetLength(0);
        Cols = initialData.GetLength(1);
        _data = new double[Rows, Cols];
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                _data[r, c] = initialData[r, c];
            }
        }
    }

    public double this[int row, int col]
    {
        get
        {
            ValidateIndices(row, col);
            return _data[row, col];
        }
        set
        {
            ValidateIndices(row, col);
            _data[row, col] = value;
        }
    }

    public static CustomMatrix Identity(int size)
    {
        var m = new CustomMatrix(size, size);
        for (int i = 0; i < size; i++)
        {
            m[i, i] = 1.0;
        }
        return m;
    }

    public CustomMatrix Transpose()
    {
        var result = new CustomMatrix(Cols, Rows);
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                result[c, r] = _data[r, c];
            }
        }
        return result;
    }

    public CustomMatrix Add(CustomMatrix other)
    {
        if (Rows != other.Rows || Cols != other.Cols)
            throw new InvalidOperationException("Matrix dimensions must match for addition.");

        var result = new CustomMatrix(Rows, Cols);
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                result[r, c] = _data[r, c] + other[r, c];
            }
        }
        return result;
    }

    public CustomMatrix Subtract(CustomMatrix other)
    {
        if (Rows != other.Rows || Cols != other.Cols)
            throw new InvalidOperationException("Matrix dimensions must match for subtraction.");

        var result = new CustomMatrix(Rows, Cols);
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                result[r, c] = _data[r, c] - other[r, c];
            }
        }
        return result;
    }

    public CustomMatrix Scale(double scalar)
    {
        var result = new CustomMatrix(Rows, Cols);
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < Cols; c++)
            {
                result[r, c] = _data[r, c] * scalar;
            }
        }
        return result;
    }

    public CustomMatrix Multiply(CustomMatrix other)
    {
        if (Cols != other.Rows)
            throw new InvalidOperationException($"Cannot multiply {Rows}x{Cols} matrix by {other.Rows}x{other.Cols} matrix.");

        var result = new CustomMatrix(Rows, other.Cols);
        for (int r = 0; r < Rows; r++)
        {
            for (int c = 0; c < other.Cols; c++)
            {
                double sum = 0;
                for (int k = 0; k < Cols; k++)
                {
                    sum += _data[r, k] * other[k, c];
                }
                result[r, c] = sum;
            }
        }
        return result;
    }

    public double RowSum(int row)
    {
        if (row < 0 || row >= Rows) throw new ArgumentOutOfRangeException(nameof(row));
        double sum = 0;
        for (int c = 0; c < Cols; c++) sum += _data[row, c];
        return sum;
    }

    public double ColumnSum(int col)
    {
        if (col < 0 || col >= Cols) throw new ArgumentOutOfRangeException(nameof(col));
        double sum = 0;
        for (int r = 0; r < Rows; r++) sum += _data[r, col];
        return sum;
    }

    public double Trace()
    {
        int dim = Math.Min(Rows, Cols);
        double sum = 0;
        for (int i = 0; i < dim; i++) sum += _data[i, i];
        return sum;
    }

    public bool IsSymmetric(double tolerance = 1e-6)
    {
        if (Rows != Cols) return false;
        for (int r = 0; r < Rows; r++)
        {
            for (int c = r + 1; c < Cols; c++)
            {
                if (Math.Abs(_data[r, c] - _data[c, r]) > tolerance)
                    return false;
            }
        }
        return true;
    }

    public double[][] ToJaggedRows()
    {
        var rows = new double[Rows][];
        for (int r = 0; r < Rows; r++)
        {
            rows[r] = new double[Cols];
            for (int c = 0; c < Cols; c++)
            {
                rows[r][c] = _data[r, c];
            }
        }
        return rows;
    }

    public string ToFormattedString(string[]? rowLabels = null, string[]? colLabels = null)
    {
        var sb = new StringBuilder();
        if (colLabels != null && colLabels.Length == Cols)
        {
            sb.Append(rowLabels != null ? "            " : "");
            for (int c = 0; c < Cols; c++)
            {
                sb.Append(colLabels[c].PadRight(10));
            }
            sb.AppendLine();
        }

        for (int r = 0; r < Rows; r++)
        {
            if (rowLabels != null && r < rowLabels.Length)
            {
                sb.Append(rowLabels[r].PadRight(12));
            }
            for (int c = 0; c < Cols; c++)
            {
                sb.Append(_data[r, c].ToString("F1").PadRight(10));
            }
            sb.AppendLine();
        }
        return sb.ToString();
    }

    private void ValidateIndices(int row, int col)
    {
        if (row < 0 || row >= Rows) throw new ArgumentOutOfRangeException(nameof(row));
        if (col < 0 || col >= Cols) throw new ArgumentOutOfRangeException(nameof(col));
    }
}
