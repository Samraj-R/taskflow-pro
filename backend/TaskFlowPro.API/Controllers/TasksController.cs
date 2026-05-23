using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TaskFlowPro.API.DTOs;
using TaskFlowPro.API.Services;

namespace TaskFlowPro.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _tasks;
    public TasksController(ITaskService tasks) => _tasks = tasks;

    private int    UserId   => int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
    private string UserRole => User.FindFirstValue(ClaimTypes.Role)!;

    [HttpGet]
    public async Task<IActionResult> GetAll([FromQuery] TaskQueryParams q)
        => Ok(await _tasks.GetAllAsync(q, UserId, UserRole));

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(int id)
    {
        var t = await _tasks.GetByIdAsync(id);
        return t == null ? NotFound() : Ok(t);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest r)
    {
        var t = await _tasks.CreateAsync(r, UserId);
        return CreatedAtAction(nameof(GetById), new { id = t.Id }, t);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest r)
    {
        var t = await _tasks.UpdateAsync(id, r);
        return t == null ? NotFound() : Ok(t);
    }

    [HttpDelete("{id}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> Delete(int id)
        => await _tasks.DeleteAsync(id) ? NoContent() : NotFound();
}
