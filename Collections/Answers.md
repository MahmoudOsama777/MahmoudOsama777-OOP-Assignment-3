IReadOnlyDictionary<TKey, TValue>: is a Dictionary but only expose read operation and cannot add or insert or remove like Dictionary and i return it by public method for abstraction

SortedDictionary<TKey, TValue>: is a Dictionary but every item added in it sorted automatically ordered in binary tree and lookup speed is O(log n) and use it when i need sorted elements by key

- S1 : Dictionary , Becuase it is fast for lookups
- S2 : Hashset , Because it removes dublications
- S3 : List , Because it doesn't remove dublications and doesn't order elements
- S4 : IReadOnlyDictionary , Because it cannot add or delete from it 
- S5 : SortedDictionary , Because it sort elements to print it in ordered way
- S6 : IEnumerable , Because it use for iterations by loops