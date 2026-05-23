using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlowPro.API.DTOs;
using TaskFlowPro.API.Services;

namespace TaskFlowPro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectService _projects;
    public ProjectsController(IProjectService projects) => _projects = projects;

    private int    UserId   => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string UserRole => User.FindFirstValue(ClaimTypes.Role)!;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] QueryParams q)
        => Ok(await _projects.GetAllAsync(q, UserId, UserRole));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var p = await _projects.GetByIdAsync(id);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest r)
    {
        var p = await _projects.CreateAsync(r, UserId);
        return CreatedAtAction(nameof(GetById), new { id = p.Id }, p);
    }

    [HttpPut("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectRequest r)
    {
        var p = await _projects.UpdateAsync(id, r);
        return p == null ? NotFound() : Ok(p);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
        => await _projects.DeleteAsync(id) ? NoContent() : NotFound();
}
