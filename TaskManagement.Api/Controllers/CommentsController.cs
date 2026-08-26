using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class CommentsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public CommentsController(ApplicationDbContext context)
    {
        _context = context;
    }

    [HttpGet("task/{taskId:int}")]
    public async Task<IActionResult> GetTaskComments(int taskId)
    {
        var comments = await _context.Comments
            .AsNoTracking()
            .Where(x => x.TaskItemId == taskId)
            .Include(x => x.User)
            .OrderBy(x => x.CreatedAt)
            .Select(x => new
            {
                id = x.Id,
                taskItemId = x.TaskItemId,
                userId = x.UserId,
                userName = x.User.FirstName + " " + x.User.LastName,
                content = x.Content,
                createdAt = x.CreatedAt
            })
            .ToListAsync();

        return Ok(comments);
    }

    [HttpPost]
    public async Task<IActionResult> AddComment(
        [FromBody] CreateCommentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Content))
        {
            return BadRequest(new
            {
                message = "Comment cannot be empty."
            });
        }

        var taskExists = await _context.Tasks
            .AnyAsync(x => x.Id == request.TaskItemId);

        if (!taskExists)
        {
            return NotFound(new
            {
                message = "Task not found."
            });
        }

        var userIdClaim = User.FindFirstValue(
            ClaimTypes.NameIdentifier);

        if (!int.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized();
        }

        var comment = new Comment
        {
            TaskItemId = request.TaskItemId,
            UserId = userId,
            Content = request.Content.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.Comments.Add(comment);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "Comment added successfully.",
            id = comment.Id
        });
    }
}

public class CreateCommentRequest
{
    public int TaskItemId { get; set; }

    public string Content { get; set; } = string.Empty;
}