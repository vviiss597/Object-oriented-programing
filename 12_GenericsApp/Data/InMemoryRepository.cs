using GenericsApp.Models;

namespace GenericsApp.Data;

public class InMemoryRepository<T> : IRepository<T> where T : IEntity
{
    private Dictionary <int, T> items = new();

    public void Add(T item)
    {
        if (!items.TryAdd(item.Id, item))
            throw new InvalidOperationException($"An item with Id {item.Id} already exists.");
    }

    public T? GetById(int id) => items.GetValueOrDefault(id);
    public IReadOnlyList<T> GetAll() => items.Values.ToList();

    public bool Remove(int id) => items.Remove(id);

    /* => is same as return
    public bool Remove(int id) 
    {
        return items.Remove(id);
    } 
    */
}