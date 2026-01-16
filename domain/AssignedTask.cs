namespace task_manager.domain;

public class AssignedTask : Entity<int>
{
    public Employee Employee { get; set; }
    public Task Task { get; set; }
    public DateTime AssignationDate { get; set; }
}