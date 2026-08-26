namespace TaskManagement.Api.Models;

public class User
{
    public int Id { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public ICollection<TeamMember> TeamMemberships { get; set; }
        = new List<TeamMember>();

    public ICollection<TaskItem> AssignedTasks { get; set; }
        = new List<TaskItem>();

    public ICollection<Comment> Comments { get; set; }
        = new List<Comment>();

    public ICollection<Notification> Notifications { get; set; }
        = new List<Notification>();
}