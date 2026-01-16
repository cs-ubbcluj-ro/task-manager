namespace task_manager.repository;

public class InMemoryRepository<T> : IRepository<T>
{
    private readonly List<T> _items = new();
    public IEnumerable<T> GetAll() => _items;
    public void Add(T item) => _items.Add(item);
}