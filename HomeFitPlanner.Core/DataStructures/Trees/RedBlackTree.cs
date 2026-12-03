using System;
using HomeFitPlanner.Core.DataStructures.Arrays;

namespace HomeFitPlanner.Core.DataStructures.Trees;

public enum RbColor
{
    Red,
    Black
}

public class RbNode<TKey, TValue> where TKey : IComparable<TKey>
{
    public TKey Key { get; set; }
    public TValue Value { get; set; }
    public RbColor Color { get; set; }
    public RbNode<TKey, TValue>? Left { get; set; }
    public RbNode<TKey, TValue>? Right { get; set; }
    public RbNode<TKey, TValue>? Parent { get; set; }

    public RbNode(TKey key, TValue value, RbColor color = RbColor.Red)
    {
        Key = key;
        Value = value;
        Color = color;
    }
}

/// <summary>
/// Hand-written Red-Black Tree (RB Tree) implemented using linked list nodes.
/// Guarantees O(log N) search, insert, and range queries via color-flip and rotation fixups.
/// </summary>
public class RedBlackTree<TKey, TValue> where TKey : IComparable<TKey>
{
    public RbNode<TKey, TValue>? Root { get; private set; }
    public int Count { get; private set; }

    public void Insert(TKey key, TValue value)
    {
        var newNode = new RbNode<TKey, TValue>(key, value, RbColor.Red);
        RbNode<TKey, TValue>? parent = null;
        var current = Root;

        while (current != null)
        {
            parent = current;
            int cmp = key.CompareTo(current.Key);
            current = cmp < 0 ? current.Left : current.Right;
        }

        newNode.Parent = parent;
        if (parent == null)
        {
            Root = newNode;
        }
        else if (key.CompareTo(parent.Key) < 0)
        {
            parent.Left = newNode;
        }
        else
        {
            parent.Right = newNode;
        }

        Count++;
        FixInsert(newNode);
    }

    private void FixInsert(RbNode<TKey, TValue> z)
    {
        while (z.Parent != null && z.Parent.Color == RbColor.Red)
        {
            var grandparent = z.Parent.Parent;
            if (grandparent == null) break;

            if (z.Parent == grandparent.Left)
            {
                var uncle = grandparent.Right;
                if (uncle != null && uncle.Color == RbColor.Red)
                {
                    z.Parent.Color = RbColor.Black;
                    uncle.Color = RbColor.Black;
                    grandparent.Color = RbColor.Red;
                    z = grandparent;
                }
                else
                {
                    if (z == z.Parent.Right)
                    {
                        z = z.Parent;
                        RotateLeft(z);
                    }
                    z.Parent!.Color = RbColor.Black;
                    grandparent.Color = RbColor.Red;
                    RotateRight(grandparent);
                }
            }
            else
            {
                var uncle = grandparent.Left;
                if (uncle != null && uncle.Color == RbColor.Red)
                {
                    z.Parent.Color = RbColor.Black;
                    uncle.Color = RbColor.Black;
                    grandparent.Color = RbColor.Red;
                    z = grandparent;
                }
                else
                {
                    if (z == z.Parent.Left)
                    {
                        z = z.Parent;
                        RotateRight(z);
                    }
                    z.Parent!.Color = RbColor.Black;
                    grandparent.Color = RbColor.Red;
                    RotateLeft(grandparent);
                }
            }
        }

        if (Root != null)
            Root.Color = RbColor.Black;
    }

    private void RotateLeft(RbNode<TKey, TValue> x)
    {
        var y = x.Right;
        if (y == null) return;

        x.Right = y.Left;
        if (y.Left != null) y.Left.Parent = x;

        y.Parent = x.Parent;
        if (x.Parent == null) Root = y;
        else if (x == x.Parent.Left) x.Parent.Left = y;
        else x.Parent.Right = y;

        y.Left = x;
        x.Parent = y;
    }

    private void RotateRight(RbNode<TKey, TValue> y)
    {
        var x = y.Left;
        if (x == null) return;

        y.Left = x.Right;
        if (x.Right != null) x.Right.Parent = y;

        x.Parent = y.Parent;
        if (y.Parent == null) Root = x;
        else if (y == y.Parent.Left) y.Parent.Left = x;
        else y.Parent.Right = x;

        x.Right = y;
        y.Parent = x;
    }

    /// <summary>Recursive search returning all values matching key.</summary>
    public CustomArray<TValue> Search(TKey key)
    {
        var results = new CustomArray<TValue>();
        SearchRec(Root, key, results);
        return results;
    }

    private void SearchRec(RbNode<TKey, TValue>? node, TKey key, CustomArray<TValue> results)
    {
        if (node == null) return;
        int cmp = key.CompareTo(node.Key);
        if (cmp == 0) results.Add(node.Value);
        if (cmp <= 0) SearchRec(node.Left, key, results);
        if (cmp >= 0) SearchRec(node.Right, key, results);
    }

    /// <summary>Iterative search in the Red-Black Tree.</summary>
    public bool SearchIterative(TKey key, out TValue value)
    {
        var current = Root;
        while (current != null)
        {
            int cmp = key.CompareTo(current.Key);
            if (cmp == 0)
            {
                value = current.Value;
                return true;
            }
            current = cmp < 0 ? current.Left : current.Right;
        }
        value = default!;
        return false;
    }

    public CustomArray<TValue> InOrderTraversal()
    {
        var list = new CustomArray<TValue>();
        InOrderRec(Root, list);
        return list;
    }

    private void InOrderRec(RbNode<TKey, TValue>? node, CustomArray<TValue> list)
    {
        if (node == null) return;
        InOrderRec(node.Left, list);
        list.Add(node.Value);
        InOrderRec(node.Right, list);
    }

    public CustomArray<TValue> GetRange(TKey minKey, TKey maxKey)
    {
        var list = new CustomArray<TValue>();
        RangeRec(Root, minKey, maxKey, list);
        return list;
    }

    private void RangeRec(RbNode<TKey, TValue>? node, TKey minKey, TKey maxKey, CustomArray<TValue> list)
    {
        if (node == null) return;
        if (node.Key.CompareTo(minKey) > 0) RangeRec(node.Left, minKey, maxKey, list);
        if (node.Key.CompareTo(minKey) >= 0 && node.Key.CompareTo(maxKey) <= 0) list.Add(node.Value);
        if (node.Key.CompareTo(maxKey) < 0) RangeRec(node.Right, minKey, maxKey, list);
    }

    public int GetHeight() => GetHeightRec(Root);

    private int GetHeightRec(RbNode<TKey, TValue>? node)
    {
        if (node == null) return 0;
        int l = GetHeightRec(node.Left);
        int r = GetHeightRec(node.Right);
        return 1 + (l > r ? l : r);
    }

    public bool VerifyRedBlackProperties(out int blackHeight)
    {
        blackHeight = 0;
        if (Root == null) return true;
        if (Root.Color != RbColor.Black) return false;
        int bh = ValidateRec(Root);
        if (bh < 0) return false;
        blackHeight = bh;
        return true;
    }

    private int ValidateRec(RbNode<TKey, TValue>? node)
    {
        if (node == null) return 1;
        if (node.Color == RbColor.Red)
        {
            if ((node.Left != null && node.Left.Color == RbColor.Red) ||
                (node.Right != null && node.Right.Color == RbColor.Red))
                return -1;
        }
        int lb = ValidateRec(node.Left);
        int rb = ValidateRec(node.Right);
        if (lb < 0 || rb < 0 || lb != rb) return -1;
        return lb + (node.Color == RbColor.Black ? 1 : 0);
    }

    public void Clear()
    {
        Root = null;
        Count = 0;
    }
}
