using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

using TaskManagement.Api.Controllers;
using TaskManagement.Api.Data;
using TaskManagement.Api.Models;
using TaskManagement.Api.Services;
using TaskManagement.Api.DTOs;

namespace TaskManagement.Api.Tests;

public class TasksControllerTests
{
    private ApplicationDbContext CreateContext()
    {
        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new ApplicationDbContext(options);
    }

    private TasksController CreateController(
        ApplicationDbContext context,
        int userId,
        string role)
    {
        var notificationService =
            new NotificationService(context);

        var controller =
            new TasksController(
                context,
                notificationService);

        var claims = new List<Claim>
        {
            new(
                ClaimTypes.NameIdentifier,
                userId.ToString()),

            new(
                ClaimTypes.Role,
                role)
        };

        var identity =
            new ClaimsIdentity(
                claims,
                "TestAuthentication");

        var principal =
            new ClaimsPrincipal(identity);

        controller.ControllerContext =
            new ControllerContext
            {
                HttpContext =
                    new DefaultHttpContext
                    {
                        User = principal
                    }
            };

        return controller;
    }

    private async Task SeedBasicData(
        ApplicationDbContext context)
    {
        var manager = new User
        {
            Id = 2,
            FirstName = "Manager",
            LastName = "User",
            Email = "manager@test.com",
            PasswordHash = "hash",
            Role = "Manager",
            IsActive = true
        };

        var user = new User
        {
            Id = 3,
            FirstName = "Demo",
            LastName = "User",
            Email = "user@test.com",
            PasswordHash = "hash",
            Role = "User",
            IsActive = true
        };

        var team = new Team
        {
            Id = 1,
            Name = "Engineering",
            Description = "Development team",
            ManagerId = 2
        };

        var teamMember = new TeamMember
        {
            TeamId = 1,
            UserId = 3
        };

        context.Users.AddRange(
            manager,
            user);

        context.Teams.Add(team);

        context.TeamMembers.Add(teamMember);

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task CreateTask_WithValidData_ShouldCreateTask()
    {
        // Arrange
        using var context = CreateContext();

        await SeedBasicData(context);

        var controller =
            CreateController(
                context,
                userId: 2,
                role: "Manager");

        var request = new CreateTaskRequest
        {
            Title = "Test Task",
            Description = "Testing task creation",
            Priority = "High",
            DueDate = DateTime.UtcNow.AddDays(3),
            TeamId = 1,
            AssignedToId = 3
        };

        // Act
        var result =
            await controller.CreateTask(request);

        // Assert
        var created =
            await context.Tasks
                .FirstOrDefaultAsync();

        Assert.NotNull(created);

        Assert.Equal(
            "Test Task",
            created.Title);

        Assert.Equal(
            "To Do",
            created.Status);

        Assert.Equal(
            "High",
            created.Priority);

        Assert.Equal(
            1,
            created.TeamId);

        Assert.Equal(
            3,
            created.AssignedToId);
    }

    [Fact]
    public async Task CreateTask_WithInvalidPriority_ShouldReturnBadRequest()
    {
        // Arrange
        using var context = CreateContext();

        await SeedBasicData(context);

        var controller =
            CreateController(
                context,
                userId: 2,
                role: "Manager");

        var request = new CreateTaskRequest
        {
            Title = "Test Task",
            Description = "Testing",
            Priority = "InvalidPriority",
            DueDate = DateTime.UtcNow.AddDays(3),
            TeamId = 1,
            AssignedToId = 3
        };

        // Act
        var result =
            await controller.CreateTask(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(
            result);
    }

    [Fact]
    public async Task CreateTask_WhenUserIsNotTeamMember_ShouldReturnBadRequest()
    {
        // Arrange
        using var context = CreateContext();

        await SeedBasicData(context);

        // Add another active user who is NOT
        // a member of Engineering.
        context.Users.Add(
            new User
            {
                Id = 4,
                FirstName = "Other",
                LastName = "User",
                Email = "other@test.com",
                PasswordHash = "hash",
                Role = "User",
                IsActive = true
            });

        await context.SaveChangesAsync();

        var controller =
            CreateController(
                context,
                userId: 2,
                role: "Manager");

        var request = new CreateTaskRequest
        {
            Title = "Invalid Assignment",
            Description = "User is not team member",
            Priority = "Medium",
            DueDate = DateTime.UtcNow.AddDays(3),
            TeamId = 1,
            AssignedToId = 4
        };

        // Act
        var result =
            await controller.CreateTask(request);

        // Assert
        Assert.IsType<BadRequestObjectResult>(
            result);

        Assert.Empty(
            context.Tasks);
    }

    [Fact]
    public async Task UpdateStatus_WhenUserOwnsTask_ShouldUpdateStatus()
    {
        // Arrange
        using var context = CreateContext();

        await SeedBasicData(context);

        var task = new TaskItem
        {
            Id = 1,
            Title = "My Task",
            Description = "Test",
            Status = "To Do",
            Priority = "Medium",
            DueDate = DateTime.UtcNow.AddDays(2),
            TeamId = 1,
            AssignedToId = 3,
            CreatedById = 2,
            CreatedAt = DateTime.UtcNow
        };

        context.Tasks.Add(task);

        await context.SaveChangesAsync();

        var controller =
            CreateController(
                context,
                userId: 3,
                role: "User");

        var request =
            new UpdateTaskStatusRequest
            {
                Status = "In Progress"
            };

        // Act
        var result =
            await controller.UpdateStatus(
                1,
                request);

        // Assert
        var updated =
            await context.Tasks
                .FirstAsync(x => x.Id == 1);

        Assert.Equal(
            "In Progress",
            updated.Status);

        Assert.IsType<OkObjectResult>(
            result);
    }

    [Fact]
    public async Task UpdateStatus_WhenUserDoesNotOwnTask_ShouldReturnForbid()
    {
        // Arrange
        using var context = CreateContext();

        await SeedBasicData(context);

        // Task belongs to User ID 3
        var task = new TaskItem
        {
            Id = 1,
            Title = "Another User Task",
            Description = "Security test",
            Status = "To Do",
            Priority = "Medium",
            DueDate = DateTime.UtcNow.AddDays(2),
            TeamId = 1,
            AssignedToId = 3,
            CreatedById = 2,
            CreatedAt = DateTime.UtcNow
        };

        context.Tasks.Add(task);

        await context.SaveChangesAsync();

        // Login as User ID 4
        // User 4 does NOT own the task.
        context.Users.Add(
            new User
            {
                Id = 4,
                FirstName = "Other",
                LastName = "User",
                Email = "other@test.com",
                PasswordHash = "hash",
                Role = "User",
                IsActive = true
            });

        await context.SaveChangesAsync();

        var controller =
            CreateController(
                context,
                userId: 4,
                role: "User");

        var request =
            new UpdateTaskStatusRequest
            {
                Status = "Done"
            };

        // Act
        var result =
            await controller.UpdateStatus(
                1,
                request);

        // Assert
        Assert.IsType<ForbidResult>(result);

        // Verify the task was NOT changed.
        var unchangedTask =
            await context.Tasks
                .FirstAsync(x => x.Id == 1);

        Assert.Equal(
            "To Do",
            unchangedTask.Status);
    }

    [Fact]
    public async Task CreateTask_WhenUserRole_ShouldReturnForbid()
    {
        // Arrange
        using var context = CreateContext();

        await SeedBasicData(context);

        // Login as normal User
        var controller =
            CreateController(
                context,
                userId: 3,
                role: "User");

        var request = new CreateTaskRequest
        {
            Title = "Unauthorized Task",
            Description = "User should not create tasks",
            Priority = "Medium",
            DueDate = DateTime.UtcNow.AddDays(3),
            TeamId = 1,
            AssignedToId = 3
        };

        // Act
        var result =
            await controller.CreateTask(request);

        // Assert
        Assert.IsType<ForbidResult>(result);

        // Verify no task was created
        Assert.Empty(context.Tasks);
    }
}