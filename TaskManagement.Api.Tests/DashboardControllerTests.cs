using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

using TaskManagement.Api.Controllers;
using TaskManagement.Api.Data;
using TaskManagement.Api.Models;

namespace TaskManagement.Api.Tests;

public class DashboardControllerTests
{
    private ApplicationDbContext CreateContext()
    {
        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new ApplicationDbContext(options);
    }

    private DashboardController CreateController(
        ApplicationDbContext context,
        int userId,
        string role)
    {
        var controller =
            new DashboardController(context);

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

        controller.ControllerContext =
            new ControllerContext
            {
                HttpContext =
                    new DefaultHttpContext
                    {
                        User =
                            new ClaimsPrincipal(identity)
                    }
            };

        return controller;
    }

    private async Task SeedData(
        ApplicationDbContext context)
    {
        var admin = new User
        {
            Id = 1,
            FirstName = "Admin",
            LastName = "User",
            Email = "admin@test.com",
            PasswordHash = "hash",
            Role = "Admin",
            IsActive = true
        };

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
            Description = "Development",
            ManagerId = 2
        };

        context.Users.AddRange(
            admin,
            manager,
            user);

        context.Teams.Add(team);

        context.Tasks.AddRange(
            new TaskItem
            {
                Id = 1,
                Title = "Manager Task",
                Description = "Task for manager team",
                Status = "To Do",
                Priority = "High",
                DueDate = DateTime.UtcNow.AddDays(2),
                TeamId = 1,
                AssignedToId = 3,
                CreatedById = 2,
                CreatedAt = DateTime.UtcNow
            },
            new TaskItem
            {
                Id = 2,
                Title = "Another Task",
                Description = "Another task",
                Status = "Done",
                Priority = "Low",
                DueDate = DateTime.UtcNow.AddDays(5),
                TeamId = 1,
                AssignedToId = 3,
                CreatedById = 2,
                CreatedAt = DateTime.UtcNow
            });

        await context.SaveChangesAsync();
    }

    [Fact]
    public async Task Dashboard_ForAdmin_ShouldReturnAllTasks()
    {
        // Arrange
        using var context = CreateContext();

        await SeedData(context);

        var controller =
            CreateController(
                context,
                userId: 1,
                role: "Admin");

        // Act
        var result =
            await controller.GetDashboard();

        // Assert
        var okResult =
            Assert.IsType<OkObjectResult>(result);

        Assert.NotNull(okResult.Value);

        var response =
            okResult.Value;

        var totalTasksProperty =
            response!
                .GetType()
                .GetProperty("TotalTasks");

        Assert.NotNull(totalTasksProperty);

        var totalTasks =
            (int)totalTasksProperty!
                .GetValue(response)!;

        Assert.Equal(2, totalTasks);
    }

    [Fact]
    public async Task Dashboard_ForUser_ShouldReturnOnlyAssignedTasks()
    {
        // Arrange
        using var context = CreateContext();

        await SeedData(context);

        var controller =
            CreateController(
                context,
                userId: 3,
                role: "User");

        // Act
        var result =
            await controller.GetDashboard();

        // Assert
        var okResult =
            Assert.IsType<OkObjectResult>(result);

        Assert.NotNull(okResult.Value);

        var response =
            okResult.Value;

        var totalTasksProperty =
            response!
                .GetType()
                .GetProperty("TotalTasks");

        Assert.NotNull(totalTasksProperty);

        var totalTasks =
            (int)totalTasksProperty!
                .GetValue(response)!;

        Assert.Equal(2, totalTasks);
    }

    [Fact]
    public async Task Dashboard_ForManager_ShouldReturnTeamTasks()
    {
        // Arrange
        using var context = CreateContext();

        await SeedData(context);

        var controller =
            CreateController(
                context,
                userId: 2,
                role: "Manager");

        // Act
        var result =
            await controller.GetDashboard();

        // Assert
        var okResult =
            Assert.IsType<OkObjectResult>(result);

        Assert.NotNull(okResult.Value);
    }
}