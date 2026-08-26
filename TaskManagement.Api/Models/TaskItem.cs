namespace TaskManagement.Api.Models;

public class TaskItem
{
    public int Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public string Status { get; set; } = "To Do";

    public string Priority { get; set; } = "Medium";

    public DateTime? DueDate { get; set; }

    public int TeamId { get; set; }

    public int AssignedToId { get; set; }

    public int CreatedById { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    public Team Team { get; set; } = null!;

    public User AssignedTo { get; set; } = null!;

    public User CreatedBy { get; set; } = null!;

    public ICollection<Comment> Comments { get; set; }
        = new List<Comment>();
}