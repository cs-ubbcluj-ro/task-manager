using task_manager.domain;
using task_manager.repository;

namespace task_manager.service;

public class EmployeeService
{
    private readonly InMemoryRepository<Employee> _employeeRepo = new();
    private int _employeeId = 1;

    public void AddEmployee(string name, double salary, Level level)
    {
        _employeeRepo.Add(new Employee { Id = _employeeId++, Name = name, Salary = salary, Level = level });
    }

    public IEnumerable<IGrouping<Level, Employee>> GetEmployeesGroupedByLevel()
    {
        return _employeeRepo.GetAll().GroupBy(e => e.Level);
    }

    public Employee? GetEmployeeById(int id)
    {
        return _employeeRepo.GetAll().FirstOrDefault(e => e.Id == id);
    }
}