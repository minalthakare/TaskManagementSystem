namespace TaskManagement.Api.DTOs;

public class CreateTeamRequest
{
    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int ManagerId { get; set; }
}

public class AddTeamMemberRequest
{
    public int UserId { get; set; }
}

public class TeamMemberResponse
{
    public int UserId { get; set; }

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}

public class TeamResponse
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string? Description { get; set; }

    public int ManagerId { get; set; }

    public string ManagerName { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public List<TeamMemberResponse> Members { get; set; }
        = new();
}