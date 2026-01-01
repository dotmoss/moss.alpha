using System.Buffers;

namespace Analyzer.Utils;

public class ArrayPoolList<T> : IDisposable
{
    T[] _array;
    int _size;
    int _capacity;
    ArrayPool<T> _pool;

    public ArrayPoolList(int initCapacity)
    {
        _pool = ArrayPool<T>.Shared;
        _capacity = initCapacity;
        _array = _pool.Rent(_capacity);
        _size = 0;
    }

    public int Count => _size;

    public T[] Array => _array;

    public T this[int index]
    {
        get => _array[index];
        set => _array[index] = value;
    }

    public void Add(T item)
    {
        if (_size == _capacity)
        {
            Resize(_capacity << 1);
        }

        _array[_size++] = item;
    }

    public bool Remove(T item)
    {
        int index = IndexOf(item);
        if (index >= 0)
        {
            RemoveAt(index);
            return true;
        }

        return false;
    }

    public void RemoveAt(int index)
    {
        for (int i = index; i < _size - 1; i++)
        {
            _array[i] = _array[i + 1];
        }

        _size--;
    }

    public int IndexOf(T item)
    {
        for (int i = 0; i < _size; i++)
        {
            if (EqualityComparer<T>.Default.Equals(_array[i], item))
                return i;
        }

        return -1;
    }

    public void Clear()
    {
        _size = 0;
    }

    private void Resize(int newCapacity)
    {
        var newArray = _pool.Rent(newCapacity);
        System.Array.Copy(_array, newArray, _size);
        _pool.Return(_array);
        _array = newArray;
        _capacity = newCapacity;
    }

    public void Dispose()
    {
        if (_array != null)
        {
            _pool.Return(_array);
        }
    }
}