namespace ProLink.Application.DTOs.Admin;

public class AdminDashboardDto
{
    public int TotalUsers { get; set; }
    public int ActiveUsers { get; set; }
    public int SuspendedUsers { get; set; }
    public int TotalPosts { get; set; }
    public int PendingReports { get; set; }
    public int TotalCompanies { get; set; }
    public int OpenJobs { get; set; }
}
