namespace TaskFlowPro.API.Models;

public class Project
{
    public int     Id          { get; set; }
    public string  Name        { get; set; } = string.Empty;
    public string  Description { get; set; } = string.Empty;
    public ProjectStatus Status { get; set; } = ProjectStatus.Active;
    public DateTime  StartDate  { get; set; }
    public DateTime? EndDate    { get; set; }
    public DateTime  CreatedAt  { get; set; } = DateTime.UtcNow;

    public int  OwnerId { get; set; }
    public User Owner   { get; set; } = null!;

    public ICollection<TaskItem> Tasks { get; set; } = new List<TaskItem>();
}

public enum ProjectStatus { Active, OnHold, Completed, Archived }
