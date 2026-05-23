using Microsoft.EntityFrameworkCore;
using TaskFlowPro.API.Data;
using TaskFlowPro.API.DTOs;
using TaskFlowPro.API.Models;

namespace TaskFlowPro.API.Services;

public interface IProjectService
{
    Task<PagedResult<ProjectDto>> GetAllAsync(QueryParams q, int userId, string role);
    Task<ProjectDto?> GetByIdAsync(int id);
    Task<ProjectDto>  CreateAsync(CreateProjectRequest r, int ownerId);
    Task<ProjectDto?> UpdateAsync(int id, UpdateProjectRequest r);
    Task<bool>        DeleteAsync(int id);
}

public class ProjectService : IProjectService
{
    private readonly AppDbContext _db;
    public ProjectService(AppDbContext db) => _db = db;

    public async Task<PagedResult<ProjectDto>> GetAllAsync(QueryParams q, int userId, string role)
    {
        var query = _db.Projects.Include(p => p.Owner).Include(p => p.Tasks).AsQueryable();

        if (role == "Member")
            query = query.Where(p => p.Tasks.Any(t => t.AssignedToId == userId) || p.OwnerId == userId);

        if (!string.IsNullOrWhiteSpace(q.Search))
            query = query.Where(p => p.Name.Contains(q.Search) || p.Description.Contains(q.Search));

        query = q.SortBy switch
        {
            "name"   => q.SortDesc ? query.OrderByDescending(p => p.Name)   : query.OrderBy(p => p.Name),
            "status" => q.SortDesc ? query.OrderByDescending(p => p.Status) : query.OrderBy(p => p.Status),
            _        => query.OrderByDescending(p => p.CreatedAt)
        };

        var total = await query.CountAsync();
        var items = await query.Skip((q.Page - 1) * q.PageSize).Take(q.PageSize)
            .Select(p => new ProjectDto
            {
                Id = p.Id, Name = p.Name, Description = p.Description,
                Status = p.Status.ToString(), StartDate = p.StartDate, EndDate = p.EndDate,
                OwnerName = p.Owner.FullName, TaskCount = p.Tasks.Count,
                CompletedTaskCount = p.Tasks.Count(t => t.Status == Models.TaskStatus.Done)
            }).ToListAsync();

        return new PagedResult<ProjectDto> { Items = items, TotalCount = total, Page = q.Page, PageSize = q.PageSize };
    }

    public async Task<ProjectDto?> GetByIdAsync(int id) =>
        await _db.Projects.Include(p => p.Owner).Include(p => p.Tasks).Where(p => p.Id == id)
            .Select(p => new ProjectDto
            {
                Id = p.Id, Name = p.Name, Description = p.Description,
                Status = p.Status.ToString(), StartDate = p.StartDate, EndDate = p.EndDate,
                OwnerName = p.Owner.FullName, TaskCount = p.Tasks.Count,
                CompletedTaskCount = p.Tasks.Count(t => t.Status == Models.TaskStatus.Done)
            }).FirstOrDefaultAsync();

    public async Task<ProjectDto> CreateAsync(CreateProjectRequest r, int ownerId)
    {
        var p = new Project { Name = r.Name, Description = r.Description, StartDate = r.StartDate, EndDate = r.EndDate, OwnerId = ownerId };
        _db.Projects.Add(p);
        await _db.SaveChangesAsync();
        return (await GetByIdAsync(p.Id))!;
    }

    public async Task<ProjectDto?> UpdateAsync(int id, UpdateProjectRequest r)
    {
        var p = await _db.Projects.FindAsync(id);
        if (p == null) return null;
        p.Name = r.Name; p.Description = r.Description; p.EndDate = r.EndDate;
        if (Enum.TryParse<ProjectStatus>(r.Status, out var s)) p.Status = s;
        await _db.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var p = await _db.Projects.FindAsync(id);
        if (p == null) return false;
        _db.Projects.Remove(p);
        await _db.SaveChangesAsync();
        return true;
    }
}
