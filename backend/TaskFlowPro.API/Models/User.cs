namespace TaskFlowPro.API.Models;

public class User
{
    public int    Id           { get; set; }
    public string FullName     { get; set; } = string.Empty;
    public string Email        { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string Role         { get; set; } = "Member";
    public DateTime CreatedAt  { get; set; } = DateTime.UtcNow;
    public bool   IsActive     { get; set; } = true;

    public ICollection<Project>  OwnedProjects { get; set; } = new List<Project>();
    public ICollection<TaskItem> AssignedTasks { get; set; } = new List<TaskItem>();
}
