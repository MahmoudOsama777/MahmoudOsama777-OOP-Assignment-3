using Generics.Interfaces;

namespace Generics;

public class Store<T>
    where T : IHasId
{
    private readonly Dictionary<int,T> _items = new Dictionary<int, T>();

    public void Add(T item)
    {
        _items.Add(item.Id,item);
    }

    public T? GetByID(int id)
    {
        if (_items.ContainsKey(id))
            throw new InvalidOperationException("Item with the same Id already exists.");

        return _items[id];
    }

    public IReadOnlyDictionary<int,T> GetAll()
    {
        return _items;
    }

    public void Remove(int id)
    {
        _items.Remove(id);
    }
}
