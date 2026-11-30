using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using HomeFitPlanner.Core.DataStructures.HashTables;
using HomeFitPlanner.Core.DataStructures.Trees;
using HomeFitPlanner.Core.Models;

namespace HomeFitPlanner.Core.Services;

/// <summary>
/// DSA-backed Authentication and User Credential Service.
/// Relies on:
/// 1. Hand-written ChainingHashTable for O(1) user credential lookup by email/username.
/// 2. Hand-written Prefix Tree (Trie) for O(L) real-time username collision detection.
/// 3. Cryptographic Salted SHA-256 hashing for timing-attack-safe O(1) password verification.
/// User accounts and profiles are persisted to disk under Data/Users/.
/// </summary>
public class AuthService
{
    private static AuthService? _instance;
    public static AuthService Instance => _instance ??= new AuthService();

    private readonly ChainingHashTable<string, UserAccount> _userTable = new(capacity: 17);
    private readonly Trie _usernameTrie = new();

    private readonly string _usersDirectory;

    public UserAccount? CurrentUser { get; private set; }

    public AuthService()
    {
        string baseDir = AppDomain.CurrentDomain.BaseDirectory;
        _usersDirectory = Path.Combine(baseDir, "Data", "Users");
        Directory.CreateDirectory(_usersDirectory);

        LoadAllAccountsFromDisk();
    }

    // ─── Disk Persistence ──────────────────────────────────────────────────────

    /// <summary>Path to a user's JSON account file on disk.</summary>
    private string AccountFilePath(string userId) =>
        Path.Combine(_usersDirectory, $"{userId}.json");

    /// <summary>Loads all existing account JSON files into the in-memory hash table and trie on startup.</summary>
    private void LoadAllAccountsFromDisk()
    {
        if (!Directory.Exists(_usersDirectory)) return;

        foreach (var file in Directory.GetFiles(_usersDirectory, "*.json"))
        {
            try
            {
                string json = File.ReadAllText(file);
                var account = JsonSerializer.Deserialize<UserAccount>(json, JsonOptions());
                if (account != null)
                {
                    // Re-hydrate in-memory indexes
                    _userTable.Insert(account.Email, account);
                    _userTable.Insert(account.Username, account);
                    _usernameTrie.Insert(account.Username);
                    _usernameTrie.Insert(account.Email);
                }
            }
            catch
            {
                // Skip corrupt files
            }
        }
    }

    /// <summary>Saves a single account to disk (creates or overwrites its JSON file).</summary>
    public void PersistAccount(UserAccount account)
    {
        string json = JsonSerializer.Serialize(account, JsonOptions());
        File.WriteAllText(AccountFilePath(account.Id), json);
    }

    private static JsonSerializerOptions JsonOptions() => new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    // ─── Public Auth API ───────────────────────────────────────────────────────

    public (bool Success, string Message, UserAccount? User) SignUp(
        string name,
        string email,
        string username,
        string password,
        string goalStr,
        string levelStr,
        int age = 22,
        string genderStr = "Female",
        double weightKg = 65,
        double heightCm = 162)
    {
        if (string.IsNullOrWhiteSpace(name))
            return (false, "Full name is required.", null);
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@'))
            return (false, "Valid email address is required.", null);
        if (string.IsNullOrWhiteSpace(username) || username.Length < 3)
            return (false, "Username must be at least 3 characters.", null);
        if (string.IsNullOrWhiteSpace(password) || password.Length < 6)
            return (false, "Password must be at least 6 characters.", null);

        string normUser = username.Trim().ToLowerInvariant();
        string normEmail = email.Trim().ToLowerInvariant();

        // O(L) Trie availability check
        if (_usernameTrie.Contains(normUser, out int trieDepth))
            return (false, $"Username '{normUser}' is already taken (Trie Depth: {trieDepth}).", null);

        if (_userTable.ContainsKey(normEmail))
            return (false, $"Email '{normEmail}' is already registered.", null);

        Enum.TryParse<GoalType>(goalStr, true, out var goal);
        Enum.TryParse<FitnessLevel>(levelStr, true, out var level);
        Enum.TryParse<GenderType>(genderStr, true, out var gender);

        var account = CreateAccount(name.Trim(), normEmail, normUser, password, goal, level, age, gender, weightKg, heightCm);

        // Register in memory
        _userTable.Insert(account.Email, account);
        _userTable.Insert(account.Username, account);
        _usernameTrie.Insert(account.Username);
        _usernameTrie.Insert(account.Email);

        // Persist to disk immediately
        PersistAccount(account);

        // Set session
        CurrentUser = account;
        DataManager.Instance.LoadUserSession(account);

        return (true, "Account registered successfully!", account);
    }

    public (bool Success, string Message, UserAccount? User) LogIn(string identifier, string password)
    {
        if (string.IsNullOrWhiteSpace(identifier) || string.IsNullOrWhiteSpace(password))
            return (false, "Email/username and password are required.", null);

        string normId = identifier.Trim().ToLowerInvariant();

        // O(1) Average-time Hash Table retrieval
        if (!_userTable.TryGetValue(normId, out var account) || account == null)
            return (false, $"No account found for '{identifier}'.", null);

        string expectedHash = HashPassword(password, account.PasswordSalt);
        if (!CryptographicOperations.FixedTimeEquals(
            Encoding.UTF8.GetBytes(account.PasswordHash),
            Encoding.UTF8.GetBytes(expectedHash)))
        {
            return (false, "Incorrect password.", null);
        }

        CurrentUser = account;
        DataManager.Instance.LoadUserSession(account);

        return (true, $"Welcome back, {account.Name}!", account);
    }

    public void LogOut()
    {
        // Save current user data to disk before clearing session
        if (CurrentUser != null)
        {
            DataManager.Instance.PersistCurrentUserData(CurrentUser);
            PersistAccount(CurrentUser);
        }

        CurrentUser = null;
        DataManager.Instance.ClearUserSession();
    }

    // ─── DSA Inspection APIs (kept for the Performance Lab / stats panel) ───

    public object CheckUsernameTrie(string username)
    {
        if (string.IsNullOrWhiteSpace(username))
            return new { available = false, depth = 0, message = "Enter username" };

        string norm = username.Trim().ToLowerInvariant();
        bool exists = _usernameTrie.Contains(norm, out int depth);
        return new
        {
            username = norm,
            available = !exists,
            trieDepthTraversed = depth,
            timeComplexity = "O(L) - Prefix Tree Character Path",
            message = exists ? "Taken in Trie" : "Available in Trie"
        };
    }

    public object GetDsaAuthStats(string? query = null)
    {
        int bucketIndex = -1;
        int computedHash = 0;
        if (!string.IsNullOrWhiteSpace(query))
        {
            string s = query.Trim().ToLowerInvariant();
            unchecked
            {
                int hash = 5381;
                for (int i = 0; i < s.Length; i++)
                    hash = ((hash << 5) + hash) ^ s[i];
                computedHash = hash;
                bucketIndex = hash % _userTable.BucketCount;
                if (bucketIndex < 0) bucketIndex += _userTable.BucketCount;
            }
        }

        return new
        {
            userCount = _userTable.Count,
            bucketCount = _userTable.BucketCount,
            loadFactor = Math.Round(_userTable.LoadFactor, 3),
            totalCollisions = _userTable.TotalCollisions,
            trieIndexedWords = _usernameTrie.WordCount,
            hashAlgorithm = "DJB2 Polynomial Rolling Hash (h = ((h << 5) + h) ^ c)",
            collisionResolution = "Separate Chaining (Singly Linked List Buckets)",
            query,
            computedHash,
            targetBucketIndex = bucketIndex,
            complexity = new
            {
                loginLookup = "O(1) Average Time via Chaining Hash Table",
                signUpInsertion = "O(1) Hash Table Insert + O(L) Trie Insert",
                usernameCheck = "O(L) Prefix Tree Traversal (L = character length)",
                passwordVerify = "O(1) Constant-Time Salted SHA-256 Comparison"
            }
        };
    }

    // ─── Internal helpers ──────────────────────────────────────────────────────

    private UserAccount CreateAccount(string name, string email, string username, string password,
        GoalType goal, FitnessLevel level, int age, GenderType gender, double weightKg, double heightCm)
    {
        byte[] saltBytes = RandomNumberGenerator.GetBytes(16);
        string salt = Convert.ToBase64String(saltBytes);
        string hash = HashPassword(password, salt);

        var profile = new UserProfile
        {
            Name = name,
            Age = age,
            Gender = gender,
            HeightCm = heightCm,
            WeightKg = weightKg,
            Goal = goal,
            StartingLevel = level,
            WorkoutDaysPerWeek = 3,
            MinutesPerSession = 30,
            HasChairOrBench = true,
            // All progress starts at zero for new registrations
            CurrentStreak = 0,
            BestStreak = 0,
            TotalWorkoutsCompleted = 0,
            TotalMinutesExercised = 0
        };

        return new UserAccount
        {
            Name = name,
            Email = email,
            Username = username,
            PasswordHash = hash,
            PasswordSalt = salt,
            Profile = profile
        };
    }

    private static string HashPassword(string password, string salt)
    {
        byte[] saltBytes = Convert.FromBase64String(salt);
        byte[] passBytes = Encoding.UTF8.GetBytes(password);

        byte[] combined = new byte[saltBytes.Length + passBytes.Length];
        Buffer.BlockCopy(saltBytes, 0, combined, 0, saltBytes.Length);
        Buffer.BlockCopy(passBytes, 0, combined, saltBytes.Length, passBytes.Length);

        byte[] hash = SHA256.HashData(combined);
        return Convert.ToBase64String(hash);
    }
}
