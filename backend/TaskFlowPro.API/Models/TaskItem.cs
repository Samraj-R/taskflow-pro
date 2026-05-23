namespace TaskFlowPro.API.Models;

public class TaskItem
{
    public int    Id          { get; set; }
    public string Title       { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public TaskPriority Priority { get; set; } = TaskPriority.Medium;
    public TaskStatus   Status   { get; set; } = TaskStatus.Todo;
    public DateTime?  DueDate     { get; set; }
    public DateTime   CreatedAt   { get; set; } = DateTime.UtcNow;
    public DateTime?  CompletedAt { get; set; }

    public int     ProjectId { get; set; }
    public Project Project   { get; set; } = null!;

    public int?  AssignedToId { get; set; }
    public User? AssignedTo   { get; set; }

    public int  CreatedById { get; set; }
    public User CreatedBy   { get; set; } = null!;
}

public enum TaskPriority { Low, Medium, High, Critical }
public enum TaskStatus   { Todo, InProgress, InReview, Done }
