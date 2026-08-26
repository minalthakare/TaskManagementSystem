using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using TaskManagement.Api.Controllers;
using TaskManagement.Api.Data;
using TaskManagement.Api.DTOs;
using TaskManagement.Api.Services;
using Xunit;

namespace TaskManagement.Api.Tests;

public class AuthTests
{
    private ApplicationDbContext CreateContext()
    {
        var options =
            new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task Register_WithValidData_ShouldCreateUser()
    {
        // Arrange
        using var context = CreateContext();

        var jwtService = new JwtService(
            new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] =
                        "ThisIsATestJwtKeyWithAtLeast32Characters123!",
                    ["Jwt:Issuer"] = "TaskManagement.Api",
                    ["Jwt:Audience"] = "TaskManagement.Client"
                })
                .Build());

        var controller =
            new AuthController(context, jwtService);

        var request = new RegisterRequest
        {
            FirstName = "Test",
            LastName = "User",
            Email = "test@test.com",
            Password = "Password123!",
            Role = "User"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        var user = await context.Users
            .FirstOrDefaultAsync(x =>
                x.Email == "test@test.com");

        Assert.NotNull(user);
        Assert.Equal("Test", user.FirstName);
        Assert.Equal("User", user.LastName);
        Assert.Equal("User", user.Role);

        // Password must not be stored as plain text
        Assert.NotEqual(
            "Password123!",
            user.PasswordHash);
    }

    [Fact]
    public async Task Register_WithDuplicateEmail_ShouldReturnConflict()
    {
        // Arrange
        using var context = CreateContext();

        var passwordHash =
            BCrypt.Net.BCrypt.HashPassword(
                "Password123!");

        context.Users.Add(new TaskManagement.Api.Models.User
        {
            FirstName = "Existing",
            LastName = "User",
            Email = "test@test.com",
            PasswordHash = passwordHash,
            Role = "User",
            IsActive = true
        });

        await context.SaveChangesAsync();

        var jwtService = new JwtService(
            new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] =
                        "ThisIsATestJwtKeyWithAtLeast32Characters123!",
                    ["Jwt:Issuer"] = "TaskManagement.Api",
                    ["Jwt:Audience"] = "TaskManagement.Client"
                })
                .Build());

        var controller =
            new AuthController(context, jwtService);

        var request = new RegisterRequest
        {
            FirstName = "Another",
            LastName = "User",
            Email = "test@test.com",
            Password = "Password123!",
            Role = "User"
        };

        // Act
        var result = await controller.Register(request);

        // Assert
        Assert.IsType<
            Microsoft.AspNetCore.Mvc.ConflictObjectResult>(
            result);
    }

    [Fact]
    public async Task Login_WithInvalidPassword_ShouldReturnUnauthorized()
    {
        // Arrange
        using var context = CreateContext();

        context.Users.Add(new TaskManagement.Api.Models.User
        {
            FirstName = "Demo",
            LastName = "User",
            Email = "user@test.com",

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    "CorrectPassword123!"),

            Role = "User",
            IsActive = true
        });

        await context.SaveChangesAsync();

        var jwtService = new JwtService(
            new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] =
                        "ThisIsATestJwtKeyWithAtLeast32Characters123!",
                    ["Jwt:Issuer"] = "TaskManagement.Api",
                    ["Jwt:Audience"] = "TaskManagement.Client"
                })
                .Build());

        var controller =
            new AuthController(context, jwtService);

        var request = new LoginRequest
        {
            Email = "user@test.com",
            Password = "WrongPassword123!"
        };

        // Act
        var result =
            await controller.Login(request);

        // Assert
        Assert.IsType<
            Microsoft.AspNetCore.Mvc.UnauthorizedObjectResult>(
            result);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ShouldReturnToken()
    {
        // Arrange
        using var context = CreateContext();

        context.Users.Add(new TaskManagement.Api.Models.User
        {
            FirstName = "Demo",
            LastName = "User",
            Email = "user@test.com",

            PasswordHash =
                BCrypt.Net.BCrypt.HashPassword(
                    "Password123!"),

            Role = "User",
            IsActive = true
        });

        await context.SaveChangesAsync();

        var jwtService = new JwtService(
            new Microsoft.Extensions.Configuration.ConfigurationBuilder()
                .AddInMemoryCollection(new Dictionary<string, string?>
                {
                    ["Jwt:Key"] =
                        "ThisIsATestJwtKeyWithAtLeast32Characters123!",
                    ["Jwt:Issuer"] = "TaskManagement.Api",
                    ["Jwt:Audience"] = "TaskManagement.Client"
                })
                .Build());

        var controller =
            new AuthController(context, jwtService);

        var request = new LoginRequest
        {
            Email = "user@test.com",
            Password = "Password123!"
        };

        // Act
        var result =
            await controller.Login(request);

        // Assert
        var response =
            Assert.IsType<
                Microsoft.AspNetCore.Mvc.OkObjectResult>(
                result);

        Assert.NotNull(response.Value);
    }
}