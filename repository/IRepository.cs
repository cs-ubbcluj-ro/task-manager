namespace task_manager.repository;

public interface IRepository<T>
{
    IEnumerable<T> GetAll();
    void Add(T item);
}