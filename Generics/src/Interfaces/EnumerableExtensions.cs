namespace Generics.Interfaces;

public static class EnumerableExtensions
{
    public static IEnumerable<T> Page<T>(this IEnumerable<T> value, int pageNumber, int pageSize)
    {
        if (pageNumber < 0 || pageSize < 0)
            throw new ArgumentOutOfRangeException("Page size cannot be negative");

        int index = 0;

        foreach (var item in value) 
        {

            yield return item;

            if (++index >= pageSize)
                yield break;
        }
    }

    public static T? FindById<T>(this IEnumerable<T> value, int id)
        where T : IHasId
    {
        foreach (var item in value)
        {
            if (item.Id == id)
                return item;
        }

        return default;
    }

    public static IReadOnlyDictionary<int,T>? ToIdDictionary<T>(this IEnumerable<T> value)
        where T : IHasId
    {
        Dictionary<int, T> dictionary = new Dictionary<int, T>();

        foreach (var item in value)
        {
            dictionary[item.Id] = item;
        }
        return dictionary;
    }
    

    
}
