namespace UniversityManagement.Domain;

public class InMemoryRepository<T> where T : Entity
{
    private readonly List<T> _items = [];

    public void Add(T item)
    {
        ArgumentNullException.ThrowIfNull(item);

        if (_items.Any(x => x.Id == item.Id))
            throw new InvalidOperationException($"{typeof(T).Name} with id {item.Id} already exists.");

        _items.Add(item);
    }

    public void AddRange(IEnumerable<T> items)
    {
        foreach (var item in items)
            Add(item);
    }

    public bool Remove(T item)
    {
        ArgumentNullException.ThrowIfNull(item);
        return _items.Remove(item);
    }

    public T? GetById(Guid id) => _items.FirstOrDefault(x => x.Id == id);

    public IReadOnlyCollection<T> GetAll() => _items.AsReadOnly();

    public int Count => _items.Count;
}
