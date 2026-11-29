using Generics.Students;

namespace Generics;

public class Store<T>
    where T : IHasId
{
    private readonly List<T> _items = new List<T>();

    public void Add(T item)
    {
        _items.Add(item);
    }

    public T? GetByID(int id)
    {
        foreach (T item in _items)
        {
            if (item.Id == id)
                return item;
        }
        return default;
    }

    public IEnumerable<T> GetAll()
    {
        return _items;
    }

    public void Remove(int id)
    {
        for (int i = 0; i < _items.Count; i++)
        {
            if (_items[i].Id == id)
                _items.RemoveAt(i);
        }
    }
}
