using task_manager.domain;
using task_manager.repository;
using Task = task_manager.domain.Task;

namespace task_manager.service;

public class TaskService
{
    private readonly InMemoryRepository<Task> _taskRepo = new();
    private int _taskId = 1;

    public void AddTask(Difficulty difficulty, int estimatedTime)
    {
        _taskRepo.Add(new Task { Id = _taskId++, Difficulty = difficulty, EstimatedTime = estimatedTime });
    }

    public IEnumerable<Task> GetTasksSortedByEstimatedTime()
    {
        return _taskRepo.GetAll().OrderBy(t => t.EstimatedTime);
    }

    public Task? GetTaskById(int id)
    {
        return _taskRepo.GetAll().FirstOrDefault(t => t.Id == id);
    }
}