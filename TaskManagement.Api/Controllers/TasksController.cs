using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;
using TaskManagement.Api.Services;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ApplicationDbContext _context;
    private readonly INotificationService _notificationService;

    private static readonly string[] ValidStatuses =
    {
        "To Do",
        "In Progress",
        "Done"
    };

    private static readonly string[] ValidPriorities =
    {
        "Low",
        "Medium",
        "High"
    };

    public TasksController(
     ApplicationDbContext context,
     INotificationService notificationService)
    {
        _context = context;
        _notificationService = notificationService;
    }

    // GET: api/Tasks
    // Admin -> all tasks
    // Manager -> tasks belonging to their teams
    // User -> assigned tasks
    [HttpGet]
    public async Task<IActionResult> GetTasks(
        [FromQuery] string? status,
        [FromQuery] string? priority,
        [FromQuery] DateTime? deadline)
    {
        var userId = GetCurrentUserId();
        var role = GetCurrentUserRole();

        IQueryable<TaskItem> query = _context.Tasks
            .Include(x => x.Team)
            .Include(x => x.AssignedTo)
            .Include(x => x.CreatedBy);

        if (role == "User")
        {
            query = query.Where(x => x.AssignedToId == userId);
        }
        else if (role == "Manager")
        {
            query = query.Where(x =>
                x.Team.ManagerId == userId);
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(x => x.Status == status);
        }

        if (!string.IsNullOrWhiteSpace(priority))
        {
            query = query.Where(x => x.Priority == priority);
        }

        if (deadline.HasValue)
        {
            var date = deadline.Value.Date;
            var nextDate = date.AddDays(1);

            query = query.Where(x =>
                x.DueDate >= date &&
                x.DueDate < nextDate);
        }

        var tasks = await query
            .OrderBy(x => x.DueDate)
            .ThenByDescending(x => x.CreatedAt)
            .ToListAsync();

        return Ok(tasks.Select(MapTask));
    }

    // GET: api/Tasks/my-tasks
    [HttpGet("my-tasks")]
    public async Task<IActionResult> GetMyTasks()
    {
        var userId = GetCurrentUserId();

        var tasks = await _context.Tasks
            .Where(x => x.AssignedToId == userId)
            .Include(x => x.Team)
            .Include(x => x.AssignedTo)
            .Include(x => x.CreatedBy)
            .OrderBy(x => x.DueDate)
            .ToListAsync();

        return Ok(tasks.Select(MapTask));
    }

    // GET: api/Tasks/1
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetTask(int id)
    {
        var task = await _context.Tasks
            .Include(x => x.Team)
            .Include(x => x.AssignedTo)
            .Include(x => x.CreatedBy)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (task == null)
        {
            return NotFound(new
            {
                message = "Task not found."
            });
        }

        if (!CanViewTask(task))
        {
            return Forbid();
        }

        return Ok(MapTask(task));
    }

    // POST: api/Tasks
    // Only Admin and Manager can create tasks.
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> CreateTask(
        CreateTaskRequest request)
    {
        var role = GetCurrentUserRole();

        if (role != "Admin" && role != "Manager")
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new
            {
                message = "Task title is required."
            });
        }

        if (!ValidPriorities.Contains(request.Priority))
        {
            return BadRequest(new
            {
                message = "Invalid priority. Use Low, Medium or High."
            });
        }

        var team = await _context.Teams
            .FirstOrDefaultAsync(x => x.Id == request.TeamId);

        if (team == null)
        {
            return BadRequest(new
            {
                message = "Team not found."
            });
        }

        var assignedUser = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Id == request.AssignedToId &&
                x.IsActive);

        if (assignedUser == null)
        {
            return BadRequest(new
            {
                message = "Assigned user not found."
            });
        }

        // Manager can only create tasks for their own teams.
        if (GetCurrentUserRole() == "Manager" &&
            team.ManagerId != GetCurrentUserId())
        {
            return Forbid();
        }

        // Assigned user must belong to the selected team.
        var isTeamMember = await _context.TeamMembers
            .AnyAsync(x =>
                x.TeamId == request.TeamId &&
                x.UserId == request.AssignedToId);

        if (!isTeamMember)
        {
            return BadRequest(new
            {
                message =
                    "Assigned user must belong to the selected team."
            });
        }

        var currentUserId = GetCurrentUserId();

        var task = new TaskItem
        {
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            Status = "To Do",
            Priority = request.Priority,
            DueDate = request.DueDate,
            TeamId = request.TeamId,
            AssignedToId = request.AssignedToId,
            CreatedById = currentUserId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Tasks.Add(task);

        await _context.SaveChangesAsync();

        await _notificationService.CreateAsync(
    task.AssignedToId,
    "Task Assigned",
    $"Task '{task.Title}' has been assigned to you.",
    "TaskAssignment");

        await _context.Entry(task)
            .Reference(x => x.Team)
            .LoadAsync();

        await _context.Entry(task)
            .Reference(x => x.AssignedTo)
            .LoadAsync();

        await _context.Entry(task)
            .Reference(x => x.CreatedBy)
            .LoadAsync();

        return CreatedAtAction(
            nameof(GetTask),
            new { id = task.Id },
            MapTask(task));
    }

    // PUT: api/Tasks/1
    // Admin/Manager can edit task details.
    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> UpdateTask(
        int id,
        UpdateTaskRequest request)
    {
        var task = await _context.Tasks
            .Include(x => x.Team)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (task == null)
        {
            return NotFound(new
            {
                message = "Task not found."
            });
        }

        if (GetCurrentUserRole() == "Manager" &&
            task.Team.ManagerId != GetCurrentUserId())
        {
            return Forbid();
        }

        if (string.IsNullOrWhiteSpace(request.Title))
        {
            return BadRequest(new
            {
                message = "Task title is required."
            });
        }

        if (!ValidStatuses.Contains(request.Status))
        {
            return BadRequest(new
            {
                message =
                    "Invalid status. Use To Do, In Progress or Done."
            });
        }

        if (!ValidPriorities.Contains(request.Priority))
        {
            return BadRequest(new
            {
                message =
                    "Invalid priority. Use Low, Medium or High."
            });
        }

        var newTeam = await _context.Teams
            .FirstOrDefaultAsync(x => x.Id == request.TeamId);

        if (newTeam == null)
        {
            return BadRequest(new
            {
                message = "Team not found."
            });
        }

        if (GetCurrentUserRole() == "Manager" &&
            newTeam.ManagerId != GetCurrentUserId())
        {
            return Forbid();
        }

        var assignedUser = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Id == request.AssignedToId &&
                x.IsActive);

        if (assignedUser == null)
        {
            return BadRequest(new
            {
                message = "Assigned user not found."
            });
        }

        var isTeamMember = await _context.TeamMembers
            .AnyAsync(x =>
                x.TeamId == request.TeamId &&
                x.UserId == request.AssignedToId);

        if (!isTeamMember)
        {
            return BadRequest(new
            {
                message =
                    "Assigned user must belong to the selected team."
            });
        }

        task.Title = request.Title.Trim();
        task.Description = request.Description?.Trim();
        task.Priority = request.Priority;
        task.Status = request.Status;
        task.DueDate = request.DueDate;
        task.TeamId = request.TeamId;
        task.AssignedToId = request.AssignedToId;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        var updatedTask = await _context.Tasks
            .Include(x => x.Team)
            .Include(x => x.AssignedTo)
            .Include(x => x.CreatedBy)
            .FirstAsync(x => x.Id == id);

        return Ok(MapTask(updatedTask));
    }

    // PATCH: api/Tasks/1/status
    // Assigned User can update the status of their task.
    [HttpPatch("{id:int}/status")]
    public async Task<IActionResult> UpdateStatus(
        int id,
        UpdateTaskStatusRequest request)
    {
        if (!ValidStatuses.Contains(request.Status))
        {
            return BadRequest(new
            {
                message =
                    "Invalid status. Use To Do, In Progress or Done."
            });
        }

        var task = await _context.Tasks
            .FirstOrDefaultAsync(x => x.Id == id);

        if (task == null)
        {
            return NotFound(new
            {
                message = "Task not found."
            });
        }

        var currentUserId = GetCurrentUserId();
        var currentRole = GetCurrentUserRole();

        // User can update only their assigned tasks.
        // Admin/Manager can update any task they have access to.
        if (currentRole == "User" &&
            task.AssignedToId != currentUserId)
        {
            return Forbid();
        }

        if (currentRole == "Manager")
        {
            var team = await _context.Teams
                .FirstAsync(x => x.Id == task.TeamId);

            if (team.ManagerId != currentUserId)
            {
                return Forbid();
            }
        }

        var oldStatus = task.Status;

        task.Status = request.Status;
        task.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        if (oldStatus != task.Status)
        {
            await _notificationService.CreateAsync(
                task.AssignedToId,
                "Task Status Updated",
                $"Task '{task.Title}' changed from " +
                $"'{oldStatus}' to '{task.Status}'.",
                "TaskStatusUpdate");
        }

        return Ok(new
        {
            message = "Task status updated successfully.",
            taskId = task.Id,
            status = task.Status
        });
    }

    // DELETE: api/Tasks/1
    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> DeleteTask(int id)
    {
        var task = await _context.Tasks
            .Include(x => x.Team)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (task == null)
        {
            return NotFound(new
            {
                message = "Task not found."
            });
        }

        if (GetCurrentUserRole() == "Manager" &&
            task.Team.ManagerId != GetCurrentUserId())
        {
            return Forbid();
        }

        _context.Tasks.Remove(task);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Task deleted successfully."
        });
    }

    private bool CanViewTask(TaskItem task)
    {
        var userId = GetCurrentUserId();
        var role = GetCurrentUserRole();

        if (role == "Admin")
        {
            return true;
        }

        if (role == "User")
        {
            return task.AssignedToId == userId;
        }

        if (role == "Manager")
        {
            return task.Team.ManagerId == userId;
        }

        return false;
    }

    private int GetCurrentUserId()
    {
        return int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);
    }

    private string GetCurrentUserRole()
    {
        return User.FindFirstValue(
            ClaimTypes.Role) ?? string.Empty;
    }

    private static TaskResponse MapTask(TaskItem task)
    {
        return new TaskResponse
        {
            Id = task.Id,
            Title = task.Title,
            Description = task.Description,
            Status = task.Status,
            Priority = task.Priority,
            DueDate = task.DueDate,
            TeamId = task.TeamId,
            TeamName = task.Team.Name,
            AssignedToId = task.AssignedToId,
            AssignedToName =
                $"{task.AssignedTo.FirstName} {task.AssignedTo.LastName}",
            CreatedById = task.CreatedById,
            CreatedByName =
                $"{task.CreatedBy.FirstName} {task.CreatedBy.LastName}",
            CreatedAt = task.CreatedAt,
            UpdatedAt = task.UpdatedAt
        };
    }
}