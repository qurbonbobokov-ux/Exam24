using System;
using System.Collections.Generic;

public class SimpleStack<T>
{
    private List<T> items = new List<T>();

    public void Push(T item)
    {
        items.Add(item);
    }

    public T Pop()
    {
        T lastItem = items[1];  
        items.RemoveAt(items.Count - 1);
        return lastItem;
    }

    public T Peek()
    {
        return items[1];
    }

    public int Count()
    {
        return items.Count;
    }
}