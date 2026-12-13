using System;
using System.Collections.Generic;

public class DropoutStack<T>
{
    private readonly LinkedList<T> _list = new();
    public int Capacity { get; }
    public int Count => _list.Count;

    public DropoutStack(int capacity)
    {
        if (capacity <= 0)
            throw new ArgumentOutOfRangeException(nameof(capacity));
            
        Capacity = capacity;
    }

    public void Push(T item)
    {
        if (_list.Count == Capacity)
        {
            _list.RemoveLast(); // Drop the oldest item
        }
        _list.AddFirst(item);
    }

    public T Pop()
    {
        if (_list.Count == 0)
            throw new InvalidOperationException("Stack is empty.");

        T value = _list.First!.Value;
        _list.RemoveFirst();
        return value;
    }

    public T Peek()
    {
        if (_list.Count == 0)
            throw new InvalidOperationException("Stack is empty.");

        return _list.First!.Value;
    }
}
