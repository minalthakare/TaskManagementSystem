namespace TaskManagement.Api.DTOs;

public class DashboardStatusCount
{
    public string Status { get; set; } = string.Empty;

    public int Count { get; set; }
}

public class DashboardUserStatus
{
    public int UserId { get; set; }

    public string UserName { get; set; } = string.Empty;

    public int ToDo { get; set; }

    public int InProgress { get; set; }

    public int Done { get; set; }

    public int Total { get; set; }
}

public class DashboardPriorityCount
{
    public string Priority { get; set; } = string.Empty;

    public int Count { get; set; }
}

public class DashboardResponse
{
    public int TotalTasks { get; set; }

    public int ToDo { get; set; }

    public int InProgress { get; set; }

    public int Done { get; set; }

    public int OverdueTasks { get; set; }

    public int UpcomingTasks { get; set; }

    public List<DashboardStatusCount> StatusSummary { get; set; }
        = new();

    public List<DashboardUserStatus> UserStatusSummary { get; set; }
        = new();

    public List<DashboardPriorityCount> PrioritySummary { get; set; }
        = new();
}