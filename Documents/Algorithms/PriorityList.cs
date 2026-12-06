using System;
using System.Collections;
using System.Collections.Generic;

public class PriorityList<T> : IEnumerable<T> where T : IComparable<T>
{
    private readonly List<T> _items;
    private readonly IComparer<T> _comparer;

    public PriorityList()
    {
        _items = new List<T>();
        _comparer = Comparer<T>.Default;
    }

    public PriorityList(IComparer<T> comparer)
    {
        _items = new List<T>();
        _comparer = comparer ?? Comparer<T>.Default;
    }

    public PriorityList(IEnumerable<T> collection, IComparer<T> comparer)
    {
        if (collection == null) throw new ArgumentNullException(nameof(collection));
        _comparer = comparer ?? Comparer<T>.Default;
        
        _items = new List<T>(collection);
        _items.Sort(_comparer);
    }

    public void push(T item)
    {
        int index = _items.BinarySearch(item, _comparer);
        
        if (index < 0)
        {
            index = ~index;
        }
        
        _items.Insert(index, item);
    }

    public T pop()
    {
        if (_items.Count == 0)
        {
            return default(T);
        }

        T firstItem = _items[0];
        _items.RemoveAt(0);
        return firstItem;
    }

    public int size()
    {
        return _items.Count;
    }

    public IEnumerator<T> GetEnumerator()
    {
        return _items.GetEnumerator();
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
}