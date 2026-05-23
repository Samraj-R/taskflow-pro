using Microsoft.EntityFrameworkCore;
using TaskFlowPro.API.Data;
using TaskFlowPro.API.DTOs;
using TaskFlowPro.API.Models;

namespace TaskFlowPro.API.Services;

public interface IDashboardService { Task<DashboardStats> GetStatsAsync(int userId, string role); }

public class DashboardService : IDashboardService
{
    private readonly AppDbContext _db;
    public DashboardService(AppDbContext db) => _db = db;

    public async Task<DashboardStats> GetStatsAsync(int userId, string role)
    {
        var tasksQ    = _db.Tasks.AsQueryable();
        var projectsQ = _db.Projects.Include(p => p.Tasks).AsQueryable();

        if (role == "Member")
        {
            tasksQ    = tasksQ.Where(t => t.AssignedToId == userId || t.CreatedById == userId);
            projectsQ = projectsQ.Where(p => p.Tasks.Any(t => t.AssignedToId == userId) || p.OwnerId == userId);
        }

        var now = DateTime.UtcNow;

        return new DashboardStats
        {
            TotalProjects   = await projectsQ.CountAsync(),
            ActiveProjects  = await projectsQ.CountAsync(p => p.Status == ProjectStatus.Active),
            TotalTasks      = await tasksQ.CountAsync(),
            CompletedTasks  = await tasksQ.CountAsync(t => t.Status == Models.TaskStatus.Done),
            OverdueTasks    = await tasksQ.CountAsync(t => t.DueDate < now && t.Status != Models.TaskStatus.Done),
            MyOpenTasks     = await _db.Tasks.CountAsync(t => t.AssignedToId == userId && t.Status != Models.TaskStatus.Done),
            TasksByStatus   = await tasksQ.GroupBy(t => t.Status).Select(g => new TasksByStatusDto(g.Key.ToString(), g.Count())).ToListAsync(),
            TasksByPriority = await tasksQ.GroupBy(t => t.Priority).Select(g => new TasksByPriorityDto(g.Key.ToString(), g.Count())).ToListAsync(),
            ProjectProgress = await projectsQ.Take(6).Select(p => new ProjectProgressDto(p.Name, p.Tasks.Count, p.Tasks.Count(t => t.Status == Models.TaskStatus.Done))).ToListAsync()
        };
    }
}
