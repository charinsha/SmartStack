using System.Collections;
using System.Runtime.CompilerServices;
using System.Runtime.Intrinsics.X86;
using System.Security.Cryptography.X509Certificates;



public class SmartStack<T> : IEnumerable<T>
{
    private T[] _values;
    private int _count;
    public SmartStack() 
    {
        _values = new T[4];
        _count = 0;
    }
    public SmartStack(int capacity)
    {
        if (capacity < 0) 
        {
            throw new ArgumentException("Capacity can't be less than 0");
        }
        _values = new T[capacity];
        _count = 0; 
    }
    public SmartStack(IEnumerable<T> collection)
    {
        if (collection == null)
        {
            throw new ArgumentException("Collection can't be void");
        }
        int count = 0;
        foreach (T value in collection)
        {
            count++;
        }
        _values = new T[count];
        _count = count;

        int index = 0;
        foreach (var value in collection)
        {
            _values[index] = value;
            index++;
        }
        
    }
    public int Count => _count;
    public int Capacity => _values.Length;
    public void Push(T value) 
    {
        if (_count == _values.Length) 
        {
            DoubleSize();
        }
        _values[_count++] = value;
    }
    public void PushRange(IEnumerable<T> collection) 
    {
        if (collection == null) 
        {
            throw new ArgumentException(nameof(collection));
        }
        int collectionCount = 0;
        foreach (T value in collection) 
        {
            collectionCount++;
        }
        if (_values.Length < _count + collectionCount) 
        {
            while (_values.Length < _count + collectionCount) 
            {
                DoubleSize();
            }
        }
        T[] tempArray = new T[collectionCount];
        int index = 0;
        foreach (T value in collection) 
        {
            tempArray[index] = value;
            index++;
        }
        for (int i = tempArray.Length - 1; i >= 0; i--) 
        {
            _values[_count] = tempArray[i];
            _count++;
        }

    }
    public T Pop() 
    {
        if (_count == 0) 
        {
            throw new InvalidOperationException("Can't return void");
        }
        _count--;
        T value = _values[_count];
        _values[_count] = default(T);
        return value;
    }
    public T Peek()
    {
        if (_count == 0)
        {
            throw new InvalidOperationException("Can't return void");
        }
        return _values[_count-1];
    }
    public bool Contains(T value) 
    {
        for (int i = 0; i < _count; i++)
        {
            if (Equals(_values[i], value))
            {
                return true;
            }
        }
        return false;
    }
    public IEnumerator<T> GetEnumerator() 
    {
        for (int i = _count - 1; i >= 0; --i)
        {
            yield return _values[i];
        }
    }
    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }

    private void DoubleSize() 
    {
        T[] newArray = new T[_values.Length * 2];
        Array.Copy(_values, newArray, _count);
        _values = newArray;
    }
}

