using task_manager.domain;
using task_manager.repository;
using Task = task_manager.domain.Task;

namespace task_manager.service;

public class TaskManagerService
{
    private readonly InMemoryRepository<Employee> _employeeRepo = new();
    private readonly InMemoryRepository<Task> _taskRepo = new();
    private readonly InMemoryRepository<AssignedTask> _assignedTaskRepo = new();
    private int _employeeId = 1;
    private int _taskId = 1;
    private int _assignedTaskId = 1;

    public void AddEmployee(string name, double salary, Level level)
    {
        _employeeRepo.Add(new Employee { Id = _employeeId++, Name = name, Salary = salary, Level = level });
    }

    public void AddTask(Difficulty difficulty, int estimatedTime)
    {
        _taskRepo.Add(new Task { Id = _taskId++, Difficulty = difficulty, EstimatedTime = estimatedTime });
    }

    public void AssignTask(int employeeId, int taskId)
    {
        var employee = _employeeRepo.GetAll().FirstOrDefault(e => e.Id == employeeId);
        var task = _taskRepo.GetAll().FirstOrDefault(t => t.Id == taskId);
        if (employee != null && task != null)
        {
            _assignedTaskRepo.Add(new AssignedTask
                { Id = _assignedTaskId++, Employee = employee, Task = task, AssignationDate = DateTime.Now });
        }
    }

    public IEnumerable<IGrouping<Level, Employee>> GetEmployeesGroupedByLevel()
    {
        return _employeeRepo.GetAll().GroupBy(e => e.Level);
    }

    public IEnumerable<Task> GetTasksSortedByEstimatedTime()
    {
        return _taskRepo.GetAll().OrderBy(t => t.EstimatedTime);
    }

    public IEnumerable<AssignedTask> GetAssignedTasksForEmployee(int employeeId)
    {
        return _assignedTaskRepo.GetAll().Where(at => at.Employee.Id == employeeId);
    }
}