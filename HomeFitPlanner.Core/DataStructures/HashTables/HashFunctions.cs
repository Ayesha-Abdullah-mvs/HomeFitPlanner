using System;

namespace HomeFitPlanner.Core.DataStructures.HashTables;

public enum HashFunctionType
{
    Djb2,
    Division,
    Multiplication,
    PolynomialRolling
}

/// <summary>
/// Classical Hash Function implementations (Division, Multiplication, DJB2, Polynomial Rolling)
/// used across hash tables and benchmark collision analysis.
/// </summary>
public static class HashFunctions
{
    private const double KnuthGoldenRatioConjugate = 0.6180339887498949;

    public static int ComputeIndex<TKey>(TKey key, int tableSize, HashFunctionType method = HashFunctionType.Djb2) where TKey : notnull
    {
        if (tableSize <= 0) throw new ArgumentOutOfRangeException(nameof(tableSize));

        int numericKey = key is int intVal ? Math.Abs(intVal) : Math.Abs(ComputeRawStringOrObjectHash(key, method));

        return method switch
        {
            HashFunctionType.Division => DivisionHash(numericKey, tableSize),
            HashFunctionType.Multiplication => MultiplicationHash(numericKey, tableSize),
            HashFunctionType.PolynomialRolling => DivisionHash(Math.Abs(PolynomialRollingHash(key.ToString() ?? "")), tableSize),
            _ => DivisionHash(numericKey, tableSize)
        };
    }

    /// <summary>h(k) = k mod m</summary>
    public static int DivisionHash(int key, int tableSize)
    {
        int idx = key % tableSize;
        return idx < 0 ? idx + tableSize : idx;
    }

    /// <summary>h(k) = floor(m * ((k * A) mod 1)), where A = (sqrt(5) - 1) / 2</summary>
    public static int MultiplicationHash(int key, int tableSize)
    {
        double product = Math.Abs((double)key) * KnuthGoldenRatioConjugate;
        double fractional = product - Math.Floor(product);
        int idx = (int)Math.Floor(tableSize * fractional);
        return Math.Clamp(idx, 0, tableSize - 1);
    }

    public static int Djb2Hash(string input)
    {
        unchecked
        {
            int hash = 5381;
            for (int i = 0; i < input.Length; i++)
            {
                hash = ((hash << 5) + hash) ^ input[i];
            }
            return hash;
        }
    }

    public static int PolynomialRollingHash(string input, int p = 31, int mod = 1_000_000_007)
    {
        long hash = 0;
        long pPow = 1;
        for (int i = 0; i < input.Length; i++)
        {
            hash = (hash + (input[i] + 1L) * pPow) % mod;
            pPow = (pPow * p) % mod;
        }
        return (int)hash;
    }

    private static int ComputeRawStringOrObjectHash<TKey>(TKey key, HashFunctionType method) where TKey : notnull
    {
        if (key is string s)
        {
            return method == HashFunctionType.PolynomialRolling
                ? PolynomialRollingHash(s)
                : Djb2Hash(s);
        }
        return key.GetHashCode();
    }
}
