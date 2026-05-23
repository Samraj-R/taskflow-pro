namespace TaskFlowPro.API.DTOs;

// ── Auth ──────────────────────────────────────────────────────────────────────
public record LoginRequest(string Email, string Password);
public record RegisterRequest(string FullName, string Email, string Password, string Role = "Member");
public record AuthResponse(string Token, string FullName, string Email, string Role, int UserId);

// ── Pagination ────────────────────────────────────────────────────────────────
public class PagedResult<T>
{
    public List<T> Items      { get; set; } = new();
    public int TotalCount     { get; set; }
    public int Page           { get; set; }
    public int PageSize       { get; set; }
    public int TotalPages     => (int)Math.Ceiling((double)TotalCount / PageSize);
}

public class QueryParams
{
    public int    Page     { get; set; } = 1;
    public int    PageSize { get; set; } = 10;
    public string? Search  { get; set; }
    public string? SortBy  { get; set; }
    public bool   SortDesc { get; set; } = false;
}

// ── Project ───────────────────────────────────────────────────────────────────
public class ProjectDto
{
    public int    Id                 { get; set; }
    public string Name               { get; set; } = string.Empty;
    public string Description        { get; set; } = string.Empty;
    public string Status             { get; set; } = string.Empty;
    public DateTime  StartDate       { get; set; }
    public DateTime? EndDate         { get; set; }
    public string OwnerName          { get; set; } = string.Empty;
    public int    TaskCount          { get; set; }
    public int    CompletedTaskCount { get; set; }
}

public class CreateProjectRequest
{
    public string  Name        { get; set; } = string.Empty;
    public string  Description { get; set; } = string.Empty;
    public DateTime  StartDate { get; set; }
    public DateTime? EndDate   { get; set; }
}

public class UpdateProjectRequest
{
    public string  Name        { get; set; } = string.Empty;
    public string  Description { get; set; } = string.Empty;
    public string  Status      { get; set; } = string.Empty;
    public DateTime? EndDate   { get; set; }
}

// ── Task ──────────────────────────────────────────────────────────────────────
public class TaskDto
{
    public int    Id              { get; set; }
    public string Title           { get; set; } = string.Empty;
    public string Description     { get; set; } = string.Empty;
    public string Priority        { get; set; } = string.Empty;
    public string Status          { get; set; } = string.Empty;
    public DateTime? DueDate      { get; set; }
    public DateTime  CreatedAt    { get; set; }
    public DateTime? CompletedAt  { get; set; }
    public int    ProjectId       { get; set; }
    public string ProjectName     { get; set; } = string.Empty;
    public int?   AssignedToId   { get; set; }
    public string? AssignedToName { get; set; }
}

public class CreateTaskRequest
{
    public string  Title        { get; set; } = string.Empty;
    public string  Description  { get; set; } = string.Empty;
    public string  Priority     { get; set; } = "Medium";
    public DateTime? DueDate    { get; set; }
    public int    ProjectId     { get; set; }
    public int?   AssignedToId { get; set; }
}

public class UpdateTaskRequest
{
    public string  Title        { get; set; } = string.Empty;
    public string  Description  { get; set; } = string.Empty;
    public string  Priority     { get; set; } = string.Empty;
    public string  Status       { get; set; } = string.Empty;
    public DateTime? DueDate    { get; set; }
    public int?   AssignedToId { get; set; }
}

public class TaskQueryParams : QueryParams
{
    public string? Status      { get; set; }
    public string? Priority    { get; set; }
    public int?   ProjectId   { get; set; }
    public int?   AssignedToId { get; set; }
}

// ── Dashboard ─────────────────────────────────────────────────────────────────
public class DashboardStats
{
    public int TotalProjects   { get; set; }
    public int ActiveProjects  { get; set; }
    public int TotalTasks      { get; set; }
    public int CompletedTasks  { get; set; }
    public int OverdueTasks    { get; set; }
    public int MyOpenTasks     { get; set; }
    public List<TasksByStatusDto>   TasksByStatus   { get; set; } = new();
    public List<TasksByPriorityDto> TasksByPriority { get; set; } = new();
    public List<ProjectProgressDto> ProjectProgress { get; set; } = new();
}

public record TasksByStatusDto(string Status, int Count);
public record TasksByPriorityDto(string Priority, int Count);
public record ProjectProgressDto(string ProjectName, int Total, int Completed);
