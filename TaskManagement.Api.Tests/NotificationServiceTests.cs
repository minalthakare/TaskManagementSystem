using Microsoft.EntityFrameworkCore;
using TaskManagement.Api.Data;
using TaskManagement.Api.Services;

namespace TaskManagement.Api.Tests;

public class NotificationServiceTests
{
    private ApplicationDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<ApplicationDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new ApplicationDbContext(options);
    }

    [Fact]
    public async Task CreateAsync_ShouldCreateNotification()
    {
        // Arrange
        using var context = CreateContext();

        var service = new NotificationService(context);

        // Act
        await service.CreateAsync(
            userId: 3,
            title: "Task Assigned",
            message: "A new task has been assigned to you.",
            type: "TaskAssignment");

        // Assert
        var notification = await context.Notifications
            .FirstOrDefaultAsync();

        Assert.NotNull(notification);

        Assert.Equal(3, notification.UserId);
        Assert.Equal("Task Assigned", notification.Title);
        Assert.Equal(
            "A new task has been assigned to you.",
            notification.Message);

        Assert.Equal(
            "TaskAssignment",
            notification.Type);

        Assert.False(notification.IsRead);
    }
}