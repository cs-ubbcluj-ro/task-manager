using task_manager.domain;
using task_manager.service;

namespace task_manager.ui;

public class Ui
{
    private readonly TaskService _taskService = new();
    private readonly AssignedTaskService _assignedTaskService = new();
    private readonly EmployeeService _employeeService = new();

    public void Run()
    {
        while (true)
        {
            Console.WriteLine("\n1. Add Employee");
            Console.WriteLine("2. Add Task");
            Console.WriteLine("3. Assign Task");
            Console.WriteLine("4. Show Employees Grouped by Level");
            Console.WriteLine("5. Show Tasks Sorted by Estimated Time");
            Console.WriteLine("6. Show Assigned Tasks for Employee");
            Console.WriteLine("0. Exit");
            Console.Write("Select option: ");
            var input = Console.ReadLine();
            switch (input)
            {
                case "1":
                    AddEmployee();
                    break;
                case "2":
                    AddTask();
                    break;
                case "3":
                    AssignTask();
                    break;
                case "4":
                    ShowEmployeesGroupedByLevel();
                    break;
                case "5":
                    ShowTasksSortedByEstimatedTime();
                    break;
                case "6":
                    ShowAssignedTasksForEmployee();
                    break;
                case "0":
                    return;
                default:
                    Console.WriteLine("Invalid option.");
                    break;
            }
        }
    }

    private void AddEmployee()
    {
        Console.Write("Name: ");
        var name = Console.ReadLine();
        Console.Write("Salary: ");
        var salary = double.Parse(Console.ReadLine() ?? "0");
        Console.WriteLine("Level (0: Junior, 1: MidLevel, 2: Senior): ");
        var level = (Level)int.Parse(Console.ReadLine() ?? "0");
        _employeeService.AddEmployee(name, salary, level);
        Console.WriteLine("Employee added.");
    }

    private void AddTask()
    {
        Console.WriteLine("Difficulty (0: Simple, 1: Medium, 2: Difficult): ");
        var difficulty = (Difficulty)int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Estimated Time (hours): ");
        var estimatedTime = int.Parse(Console.ReadLine() ?? "0");
        _taskService.AddTask(difficulty, estimatedTime);
        Console.WriteLine("Task added.");
    }

    private void AssignTask()
    {
        Console.Write("Employee Id: ");
        var employeeId = int.Parse(Console.ReadLine() ?? "0");
        Console.Write("Task Id: ");
        var taskId = int.Parse(Console.ReadLine() ?? "0");
        _assignedTaskService.AssignTask(_employeeService.GetEmployeeById(employeeId), _taskService.GetTaskById(taskId));
        Console.WriteLine("Task assigned.");
    }

    private void ShowEmployeesGroupedByLevel()
    {
        var groups = _employeeService.GetEmployeesGroupedByLevel();
        foreach (var group in groups)
        {
            Console.WriteLine($"Level: {group.Key}");
            foreach (var emp in group)
            {
                Console.WriteLine($"  Id: {emp.Id}, Name: {emp.Name}, Salary: {emp.Salary}");
            }
        }
    }

    private void ShowTasksSortedByEstimatedTime()
    {
        var tasks = _taskService.GetTasksSortedByEstimatedTime();
        foreach (var task in tasks)
        {
            Console.WriteLine($"Id: {task.Id}, Difficulty: {task.Difficulty}, Estimated Time: {task.EstimatedTime}");
        }
    }

    private void ShowAssignedTasksForEmployee()
    {
        Console.Write("Employee Id: ");
        var employeeId = int.Parse(Console.ReadLine() ?? "0");
        var assignedTasks = _assignedTaskService.GetAssignedTasksForEmployee(employeeId);
        foreach (var at in assignedTasks)
        {
            Console.WriteLine(
                $"Task Id: {at.Task.Id}, Difficulty: {at.Task.Difficulty}, Estimated Time: {at.Task.EstimatedTime}, Assigned: {at.AssignationDate}");
        }
    }
}