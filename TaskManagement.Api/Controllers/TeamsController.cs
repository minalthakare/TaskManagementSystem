using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TeamsController : ControllerBase
{
    private readonly ApplicationDbContext _context;

    public TeamsController(ApplicationDbContext context)
    {
        _context = context;
    }

    // Admin/Manager can view all teams
    [HttpGet]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetTeams()
    {
        var teams = await _context.Teams
            .Include(x => x.Manager)
            .Include(x => x.Members)
                .ThenInclude(x => x.User)
            .OrderBy(x => x.Name)
            .ToListAsync();

        var response = teams.Select(team => new TeamResponse
        {
            Id = team.Id,
            Name = team.Name,
            Description = team.Description,
            ManagerId = team.ManagerId,
            ManagerName =
                $"{team.Manager.FirstName} {team.Manager.LastName}",
            CreatedAt = team.CreatedAt,

            Members = team.Members.Select(member =>
                new TeamMemberResponse
                {
                    UserId = member.UserId,
                    FirstName = member.User.FirstName,
                    LastName = member.User.LastName,
                    Email = member.User.Email,
                    Role = member.User.Role
                }).ToList()
        }).ToList();

        return Ok(response);
    }

    // Admin/Manager can view a specific team
    [HttpGet("{id:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> GetTeam(int id)
    {
        var team = await _context.Teams
            .Include(x => x.Manager)
            .Include(x => x.Members)
                .ThenInclude(x => x.User)
            .FirstOrDefaultAsync(x => x.Id == id);

        if (team == null)
        {
            return NotFound(new
            {
                message = "Team not found."
            });
        }

        var response = new TeamResponse
        {
            Id = team.Id,
            Name = team.Name,
            Description = team.Description,
            ManagerId = team.ManagerId,
            ManagerName =
                $"{team.Manager.FirstName} {team.Manager.LastName}",
            CreatedAt = team.CreatedAt,

            Members = team.Members.Select(member =>
                new TeamMemberResponse
                {
                    UserId = member.UserId,
                    FirstName = member.User.FirstName,
                    LastName = member.User.LastName,
                    Email = member.User.Email,
                    Role = member.User.Role
                }).ToList()
        };

        return Ok(response);
    }

    // Admin/Manager can create a team
    [HttpPost]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> CreateTeam(
        CreateTeamRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Name))
        {
            return BadRequest(new
            {
                message = "Team name is required."
            });
        }

        var manager = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Id == request.ManagerId &&
                x.IsActive);

        if (manager == null)
        {
            return BadRequest(new
            {
                message = "Manager not found."
            });
        }

        if (!manager.Role.Equals(
                "Manager",
                StringComparison.OrdinalIgnoreCase))
        {
            return BadRequest(new
            {
                message = "Selected user must have Manager role."
            });
        }

        var duplicateTeam = await _context.Teams
            .AnyAsync(x => x.Name == request.Name.Trim());

        if (duplicateTeam)
        {
            return Conflict(new
            {
                message = "A team with this name already exists."
            });
        }

        var currentUserId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var currentUserRole =
            User.FindFirstValue(ClaimTypes.Role);

        // Managers can only create teams for themselves.
        if (currentUserRole == "Manager" &&
            manager.Id != currentUserId)
        {
            return Forbid();
        }

        var team = new Team
        {
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            ManagerId = request.ManagerId,
            CreatedAt = DateTime.UtcNow
        };

        _context.Teams.Add(team);

        await _context.SaveChangesAsync();

        return CreatedAtAction(
            nameof(GetTeam),
            new { id = team.Id },
            new
            {
                message = "Team created successfully.",
                teamId = team.Id
            });
    }

    // Admin/Manager can add members
    [HttpPost("{teamId:int}/members")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> AddMember(
        int teamId,
        AddTeamMemberRequest request)
    {
        var team = await _context.Teams
            .FirstOrDefaultAsync(x => x.Id == teamId);

        if (team == null)
        {
            return NotFound(new
            {
                message = "Team not found."
            });
        }

        var user = await _context.Users
            .FirstOrDefaultAsync(x =>
                x.Id == request.UserId &&
                x.IsActive);

        if (user == null)
        {
            return NotFound(new
            {
                message = "User not found."
            });
        }

        var currentUserRole =
            User.FindFirstValue(ClaimTypes.Role);

        var currentUserId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        // Manager can manage only their own team.
        if (currentUserRole == "Manager" &&
            team.ManagerId != currentUserId)
        {
            return Forbid();
        }

        var alreadyMember = await _context.TeamMembers
            .AnyAsync(x =>
                x.TeamId == teamId &&
                x.UserId == request.UserId);

        if (alreadyMember)
        {
            return Conflict(new
            {
                message = "User is already a member of this team."
            });
        }

        var member = new TeamMember
        {
            TeamId = teamId,
            UserId = request.UserId,
            JoinedAt = DateTime.UtcNow
        };

        _context.TeamMembers.Add(member);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "User added to team successfully."
        });
    }

    // Admin/Manager can remove members
    [HttpDelete("{teamId:int}/members/{userId:int}")]
    [Authorize(Roles = "Admin,Manager")]
    public async Task<IActionResult> RemoveMember(
        int teamId,
        int userId)
    {
        var team = await _context.Teams
            .FirstOrDefaultAsync(x => x.Id == teamId);

        if (team == null)
        {
            return NotFound(new
            {
                message = "Team not found."
            });
        }

        var currentUserRole =
            User.FindFirstValue(ClaimTypes.Role);

        var currentUserId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        if (currentUserRole == "Manager" &&
            team.ManagerId != currentUserId)
        {
            return Forbid();
        }

        var member = await _context.TeamMembers
            .FirstOrDefaultAsync(x =>
                x.TeamId == teamId &&
                x.UserId == userId);

        if (member == null)
        {
            return NotFound(new
            {
                message = "Team member not found."
            });
        }

        _context.TeamMembers.Remove(member);

        await _context.SaveChangesAsync();

        return Ok(new
        {
            message = "User removed from team successfully."
        });
    }

    // User can view teams they belong to
    [HttpGet("my-teams")]
    [Authorize]
    public async Task<IActionResult> GetMyTeams()
    {
        var userId = int.Parse(
            User.FindFirstValue(
                ClaimTypes.NameIdentifier)!);

        var teams = await _context.TeamMembers
            .Where(x => x.UserId == userId)
            .Include(x => x.Team)
                .ThenInclude(x => x.Manager)
            .Select(x => new
            {
                x.Team.Id,
                x.Team.Name,
                x.Team.Description,
                x.Team.ManagerId,
                ManagerName =
                    x.Team.Manager.FirstName + " " +
                    x.Team.Manager.LastName
            })
            .ToListAsync();

        return Ok(teams);
    }
}