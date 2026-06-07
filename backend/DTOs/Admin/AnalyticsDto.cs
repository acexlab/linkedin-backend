namespace ProLink.Application.DTOs.Admin;

public class AnalyticsDto
{
    public DateTime From { get; set; }
    public DateTime To { get; set; }
    public int NewUsers { get; set; }
    public int NewPosts { get; set; }
    public int NewConnections { get; set; }
    public int NewJobApplications { get; set; }
    public Dictionary<string, int> UsersByDay { get; set; } = new();
}
