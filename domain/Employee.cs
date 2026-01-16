namespace task_manager.domain;

public class Employee : Entity<int>
{
    public string Name { get; set; }
    public double Salary { get; set; }
    public Level Level { get; set; }
}