namespace TaskManagement.Api.Models;

public class Team
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int ManagerId { get; set; }

    public User Manager { get; set; } = null!;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<TeamMember> Members { get; set; }
        = new List<TeamMember>();

    public ICollection<TaskItem> Tasks { get; set; }
        = new List<TaskItem>();
}