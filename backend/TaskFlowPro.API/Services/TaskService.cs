using Microsoft.EntityFrameworkCore;
using TaskFlowPro.API.Data;
using TaskFlowPro.API.DTOs;
using TaskFlowPro.API.Models;

namespace TaskFlowPro.API.Services;

public interface ITaskService
{
    Task<PagedResult<TaskDto>> GetAllAsync(TaskQueryParams q, int userId, string role);
    Task<TaskDto?> GetByIdAsync(int id);
    Task<TaskDto>  CreateAsync(CreateTaskRequest r, int createdById);
    Task<TaskDto?> UpdateAsync(int id, UpdateTaskRequest r);
    Task<bool>     DeleteAsync(int id);
}

public class TaskService : ITaskService
{
    private readonly AppDbContext _db;
    public TaskService(AppDbContext db) => _db = db;

    public async Task<PagedResult<TaskDto>> GetAllAsync(TaskQueryParams q, int userId, string role)
    {
        var query = _db.Tasks.Include(t => t.Project).Include(t => t.AssignedTo).AsQueryable();

        if (role == "Member")
            query = query.Where(t => t.AssignedToId == userId || t.CreatedById == userId);

        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(t => t.Title.Contains(q.Search) || t.Description.Contains(q.Search));

        if (!string.IsNullOrWhiteSpace(q.Status) && Enum.TryParse<Models.TaskStatus>(q.Status, out var ts))
            query = query.Where(t => t.Status == ts);

        if (!string.IsNullOrWhiteSpace(q.Priority) && Enum.TryParse<TaskPriority>(q.Priority, out var tp))
            query = query.Where(t => t.Priority == tp);

        if (q.ProjectId.HasValue)    query = query.Where(t => t.ProjectId == q.ProjectId);
        if (q.AssignedToId.HasValue) query = query.Where(t => t.AssignedToId == q.AssignedToId);

        query = q.SortBy switch
        {
            "title"   => q.SortDesc ? query.OrderByDescending(t => t.Title)   : query.OrderBy(t => t.Title),
            "dueDate" => q.SortDesc ? query.OrderByDescending(t => t.DueDate) : query.OrderBy(t => t.DueDate),
            "priority"=> q.SortDesc ? query.OrderByDescending(t => t.Priority): query.OrderBy(t => t.Priority),
            _         => query.OrderByDescending(t => t.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query.Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(t => ToDto(t)).ToListAsync();

        return new PagedResult<TaskDto> { Items = items, TotalCount = total, Page = q.Page, PageSize = q.PageSize };
    }

    public async Task<TaskDto?> GetByIdAsync(int id)
    {
        var t = await _db.Tasks.Include(t => t.Project).Include(t => t.AssignedTo).FirstOrDefaultAsync(t => t.Id == id);
        return t == null ? null : ToDto(t);
    }

    public async Task<TaskDto> CreateAsync(CreateTaskRequest r, int createdById)
    {
        if (!Enum.TryParse<TaskPriority>(r.Priority, out var priority)) priority = TaskPriority.Medium;
        var task = new TaskItem
        {
            Title = r.Title, Description = r.Description, Priority = priority,
            DueDate = r.DueDate, ProjectId = r.ProjectId,
            AssignedToId = r.AssignedToId, CreatedById = createdById
        };
        _db.Tasks.Add(task);
        await _db.SaveChangesAsync();
        return (await GetByIdAsync(task.Id))!;
    }

    public async Task<TaskDto?> UpdateAsync(int id, UpdateTaskRequest r)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return null;
        task.Title = r.Title; task.Description = r.Description;
        task.DueDate = r.DueDate; task.AssignedToId = r.AssignedToId;
        if (Enum.TryParse<TaskPriority>(r.Priority, out var p)) task.Priority = p;
        if (Enum.TryParse<Models.TaskStatus>(r.Status, out var s))
        {
            task.Status = s;
            if (s == Models.TaskStatus.Done && task.CompletedAt == null)
                task.CompletedAt = DateTime.UtcNow;
            else if (s != Models.TaskStatus.Done)
                task.CompletedAt = null;
        }
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await _db.Tasks.FindAsync(id);
        if (task == null) return false;
        _db.Tasks.Remove(task);
        await _db.SaveChangesAsync();
        return true;
    }

    private static TaskDto ToDto(TaskItem t) => new()
    {
        Id = t.Id, Title = t.Title, Description = t.Description,
        Priority = t.Priority.ToString(), Status = t.Status.ToString(),
        DueDate = t.DueDate, CreatedAt = t.CreatedAt, CompletedAt = t.CompletedAt,
        ProjectId = t.ProjectId, ProjectName = t.Project?.Name ?? string.Empty,
        AssignedToId = t.AssignedToId, AssignedToName = t.AssignedTo?.FullName
    };
}
