namespace task_manager.domain;

public class Task : Entity<int>
{
    public Difficulty Difficulty { get; set; }
    public int EstimatedTime { get; set; } // in hours
}