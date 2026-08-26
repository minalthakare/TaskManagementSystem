using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class DashboardController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public DashboardController(
        ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetDashboard(
    [FromQuery] string? status = null,
    [FromQuery] string? priority = null,
    [FromQuery] string? deadline = null)
    {
        var userId = GetCurrentUserId();
        var role = GetCurrentUserRole();

        var query = _context.Tasks
            .Include(x => x.AssignedTo)
            .Include(x => x.Team)
            .AsQueryable();

        // ============================================
        // ROLE-BASED FILTERING
        // ============================================

        // Admin sees everything
        if (role == "Admin")
        {
            // No additional filter
        }
        // Manager sees tasks from their teams
        else if (role == "Manager")
        {
            query = query.Where(x =>
                x.Team.ManagerId == userId);
        }
        // User sees only assigned tasks
        else
        {
            query = query.Where(x =>
                x.AssignedToId == userId);
        }

        // ============================================
        // STATUS FILTER
        // ============================================

        if (!string.IsNullOrWhiteSpace(status) &&
            !status.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x =>
                x.Status == status);
        }

        // ============================================
        // PRIORITY FILTER
        // ============================================

        if (!string.IsNullOrWhiteSpace(priority) &&
            !priority.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            query = query.Where(x =>
                x.Priority == priority);
        }

        // ============================================
        // DEADLINE FILTER
        // ============================================

        var today = DateTime.UtcNow.Date;

        if (!string.IsNullOrWhiteSpace(deadline) &&
            !deadline.Equals("All", StringComparison.OrdinalIgnoreCase))
        {
            if (deadline.Equals(
                    "overdue",
                    StringComparison.OrdinalIgnoreCase))
            {
                query = query.Where(x =>
                    x.DueDate.HasValue &&
                    x.DueDate.Value.Date < today &&
                    x.Status != "Done");
            }
            else if (deadline.Equals(
                         "upcoming",
                         StringComparison.OrdinalIgnoreCase))
            {
                var upcomingDate = today.AddDays(7);

                query = query.Where(x =>
                    x.DueDate.HasValue &&
                    x.DueDate.Value.Date >= today &&
                    x.DueDate.Value.Date <= upcomingDate &&
                    x.Status != "Done");
            }
        }

        // ============================================
        // GET FILTERED TASKS
        // ============================================

        var tasks = await query.ToListAsync();

        // ============================================
        // DASHBOARD COUNTS
        // ============================================

        var totalTasks = tasks.Count;

        var toDo = tasks.Count(x =>
            x.Status == "To Do");

        var inProgress = tasks.Count(x =>
            x.Status == "In Progress");

        var done = tasks.Count(x =>
            x.Status == "Done");

        var overdueTasks = tasks.Count(x =>
            x.DueDate.HasValue &&
            x.DueDate.Value.Date < today &&
            x.Status != "Done");

        var upcomingTasks = tasks.Count(x =>
            x.DueDate.HasValue &&
            x.DueDate.Value.Date >= today &&
            x.DueDate.Value.Date <= today.AddDays(7) &&
            x.Status != "Done");

        // ============================================
        // STATUS SUMMARY
        // ============================================

        var statusSummary = new List<DashboardStatusCount>
    {
        new()
        {
            Status = "To Do",
            Count = toDo
        },

        new()
        {
            Status = "In Progress",
            Count = inProgress
        },

        new()
        {
            Status = "Done",
            Count = done
        }
    };

        // ============================================
        // USER STATUS SUMMARY
        // ============================================

        var userStatusSummary = tasks
            .GroupBy(x => new
            {
                x.AssignedToId,
                x.AssignedTo.FirstName,
                x.AssignedTo.LastName
            })
            .Select(group => new DashboardUserStatus
            {
                UserId =
                    group.Key.AssignedToId,

                UserName =
                    $"{group.Key.FirstName} {group.Key.LastName}",

                ToDo = group.Count(x =>
                    x.Status == "To Do"),

                InProgress = group.Count(x =>
                    x.Status == "In Progress"),

                Done = group.Count(x =>
                    x.Status == "Done"),

                Total = group.Count()
            })
            .OrderBy(x => x.UserName)
            .ToList();

        // ============================================
        // PRIORITY SUMMARY
        // ============================================

        var prioritySummary =
            new List<DashboardPriorityCount>
            {
            new()
            {
                Priority = "Low",
                Count = tasks.Count(x =>
                    x.Priority == "Low")
            },

            new()
            {
                Priority = "Medium",
                Count = tasks.Count(x =>
                    x.Priority == "Medium")
            },

            new()
            {
                Priority = "High",
                Count = tasks.Count(x =>
                    x.Priority == "High")
            }
            };

        // ============================================
        // RESPONSE
        // ============================================

        var response = new DashboardResponse
        {
            TotalTasks = totalTasks,

            ToDo = toDo,

            InProgress = inProgress,

            Done = done,

            OverdueTasks = overdueTasks,

            UpcomingTasks = upcomingTasks,

            StatusSummary = statusSummary,

            UserStatusSummary = userStatusSummary,

            PrioritySummary = prioritySummary
        };

        return Ok(response);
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
}