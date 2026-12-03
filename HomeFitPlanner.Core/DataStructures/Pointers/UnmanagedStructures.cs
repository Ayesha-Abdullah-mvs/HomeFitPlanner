using System;
using System.Runtime.InteropServices;

namespace HomeFitPlanner.Core.DataStructures.Pointers;

/// <summary>
/// Hand-written unmanaged dynamic array allocated directly on the system heap.
/// Demonstrates raw pointers, pointer arithmetic (ptr + i), and explicit memory management.
/// </summary>
public unsafe sealed class PointerArray<T> : IDisposable where T : unmanaged
{
    private T* _buffer;
    private int _capacity;
    private int _count;
    private bool _disposed;

    public PointerArray(int initialCapacity = 8)
    {
        if (initialCapacity <= 0) initialCapacity = 8;
        _capacity = initialCapacity;
        _count = 0;
        _buffer = (T*)Marshal.AllocHGlobal(_capacity * sizeof(T));
        AllocatedBytes = _capacity * sizeof(T);
    }

    public int Count => _count;
    public int Capacity => _capacity;
    public long AllocatedBytes { get; private set; }
    public nint BaseAddress => (nint)_buffer;

    public T this[int index]
    {
        get
        {
            ThrowIfDisposed();
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index));
            return *(_buffer + index); // Pointer arithmetic
        }
        set
        {
            ThrowIfDisposed();
            if (index < 0 || index >= _count)
                throw new ArgumentOutOfRangeException(nameof(index));
            *(_buffer + index) = value; // Pointer arithmetic
        }
    }

    public void Add(T item)
    {
        ThrowIfDisposed();
        if (_count == _capacity)
        {
            Resize(_capacity * 2);
        }
        *(_buffer + _count) = item;
        _count++;
    }

    public bool RemoveAt(int index)
    {
        ThrowIfDisposed();
        if (index < 0 || index >= _count) return false;

        T* p = _buffer + index;
        T* end = _buffer + (_count - 1);
        while (p < end)
        {
            *p = *(p + 1);
            p++;
        }
        _count--;
        return true;
    }

    public int LinearSearchIterative(T target, Func<T, T, bool>? equals = null)
    {
        ThrowIfDisposed();
        T* ptr = _buffer;
        for (int i = 0; i < _count; i++)
        {
            T current = *(ptr + i);
            if (equals != null ? equals(current, target) : current.Equals(target))
                return i;
        }
        return -1;
    }

    public int LinearSearchRecursive(T target, int index = 0, Func<T, T, bool>? equals = null)
    {
        ThrowIfDisposed();
        if (index >= _count) return -1;
        T current = *(_buffer + index);
        if (equals != null ? equals(current, target) : current.Equals(target))
            return index;
        return LinearSearchRecursive(target, index + 1, equals);
    }

    public void ReverseInPlace()
    {
        ThrowIfDisposed();
        if (_count <= 1) return;
        T* left = _buffer;
        T* right = _buffer + (_count - 1);
        while (left < right)
        {
            T temp = *left;
            *left = *right;
            *right = temp;
            left++;
            right--;
        }
    }

    public T[] ToManagedArray()
    {
        ThrowIfDisposed();
        var result = new T[_count];
        for (int i = 0; i < _count; i++)
        {
            result[i] = *(_buffer + i);
        }
        return result;
    }

    private void Resize(int newCapacity)
    {
        int newBytes = newCapacity * sizeof(T);
        T* newBuf = (T*)Marshal.AllocHGlobal(newBytes);

        // Copy via pointer arithmetic
        T* src = _buffer;
        T* dst = newBuf;
        for (int i = 0; i < _count; i++)
        {
            *(dst + i) = *(src + i);
        }

        Marshal.FreeHGlobal((nint)_buffer);
        _buffer = newBuf;
        _capacity = newCapacity;
        AllocatedBytes = newBytes;
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(PointerArray<T>));
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            if (_buffer != null)
            {
                Marshal.FreeHGlobal((nint)_buffer);
                _buffer = null;
            }
            _count = 0;
            _capacity = 0;
            AllocatedBytes = 0;
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }

    ~PointerArray()
    {
        Dispose();
    }
}

/// <summary>
/// Unmanaged linked-list node stored on the system heap.
/// </summary>
public unsafe struct PointerLinkedNode
{
    public int Key;
    public double MetricValue;
    public PointerLinkedNode* Next;
}

/// <summary>
/// Singly linked list built using raw C# pointers on the system heap
/// (Marshal.AllocHGlobal / Marshal.FreeHGlobal) for explicit heap memory management.
/// Tracks active workout telemetry points (e.g., exercise index and workload volume).
/// </summary>
public unsafe sealed class PointerLinkedList : IDisposable
{
    private PointerLinkedNode* _head;
    private PointerLinkedNode* _tail;
    private int _count;
    private bool _disposed;

    public int Count => _count;
    public long TotalAllocations { get; private set; }
    public long TotalDeallocations { get; private set; }
    public long ActiveHeapBytes => (long)_count * sizeof(PointerLinkedNode);
    public nint HeadAddress => (nint)_head;

    public void AddFirst(int key, double metricValue)
    {
        ThrowIfDisposed();
        PointerLinkedNode* node = AllocateNode(key, metricValue);
        node->Next = _head;
        _head = node;
        if (_tail == null) _tail = node;
        _count++;
    }

    public void AddLast(int key, double metricValue)
    {
        ThrowIfDisposed();
        PointerLinkedNode* node = AllocateNode(key, metricValue);
        if (_tail == null)
        {
            _head = node;
            _tail = node;
        }
        else
        {
            _tail->Next = node;
            _tail = node;
        }
        _count++;
    }

    public bool SearchIterative(int key, out double metricValue)
    {
        ThrowIfDisposed();
        PointerLinkedNode* current = _head;
        while (current != null)
        {
            if (current->Key == key)
            {
                metricValue = current->MetricValue;
                return true;
            }
            current = current->Next;
        }
        metricValue = 0;
        return false;
    }

    public bool SearchRecursive(int key, out double metricValue)
    {
        ThrowIfDisposed();
        return SearchRecursiveCore(_head, key, out metricValue);
    }

    private static bool SearchRecursiveCore(PointerLinkedNode* node, int key, out double metricValue)
    {
        if (node == null)
        {
            metricValue = 0;
            return false;
        }
        if (node->Key == key)
        {
            metricValue = node->MetricValue;
            return true;
        }
        return SearchRecursiveCore(node->Next, key, out metricValue);
    }

    public bool Remove(int key)
    {
        ThrowIfDisposed();
        PointerLinkedNode* current = _head;
        PointerLinkedNode* prev = null;

        while (current != null)
        {
            if (current->Key == key)
            {
                if (prev == null)
                {
                    _head = current->Next;
                }
                else
                {
                    prev->Next = current->Next;
                }

                if (current == _tail)
                {
                    _tail = prev;
                }

                FreeNode(current);
                _count--;
                return true;
            }
            prev = current;
            current = current->Next;
        }

        return false;
    }

    public (int Key, double MetricValue)[] ToArray()
    {
        ThrowIfDisposed();
        var result = new (int Key, double MetricValue)[_count];
        PointerLinkedNode* current = _head;
        int idx = 0;
        while (current != null && idx < _count)
        {
            result[idx++] = (current->Key, current->MetricValue);
            current = current->Next;
        }
        return result;
    }

    public void Clear()
    {
        PointerLinkedNode* current = _head;
        while (current != null)
        {
            PointerLinkedNode* next = current->Next;
            FreeNode(current);
            current = next;
        }
        _head = null;
        _tail = null;
        _count = 0;
    }

    private PointerLinkedNode* AllocateNode(int key, double metricValue)
    {
        PointerLinkedNode* node = (PointerLinkedNode*)Marshal.AllocHGlobal(sizeof(PointerLinkedNode));
        node->Key = key;
        node->MetricValue = metricValue;
        node->Next = null;
        TotalAllocations++;
        return node;
    }

    private void FreeNode(PointerLinkedNode* node)
    {
        if (node != null)
        {
            Marshal.FreeHGlobal((nint)node);
            TotalDeallocations++;
        }
    }

    private void ThrowIfDisposed()
    {
        if (_disposed)
            throw new ObjectDisposedException(nameof(PointerLinkedList));
    }

    public void Dispose()
    {
        if (!_disposed)
        {
            Clear();
            _disposed = true;
        }
        GC.SuppressFinalize(this);
    }

    ~PointerLinkedList()
    {
        Dispose();
    }
}
