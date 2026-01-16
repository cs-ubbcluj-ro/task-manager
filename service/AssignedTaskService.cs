using task_manager.domain;
using task_manager.repository;
using Task = task_manager.domain.Task;

namespace task_manager.service;

public class AssignedTaskService
{
    private readonly InMemoryRepository<AssignedTask> _assignedTaskRepo = new();
    private int _assignedTaskId = 1;

    public void AssignTask(Employee? employee, Task? task)
    {
        if (employee != null && task != null)
        {
            _assignedTaskRepo.Add(new AssignedTask
                { Id = _assignedTaskId++, Employee = employee, Task = task, AssignationDate = DateTime.Now });
        }
    }

    public IEnumerable<AssignedTask> GetAssignedTasksForEmployee(int employeeId)
    {
        return _assignedTaskRepo.GetAll().Where(at => at.Employee.Id == employeeId);
    }
}