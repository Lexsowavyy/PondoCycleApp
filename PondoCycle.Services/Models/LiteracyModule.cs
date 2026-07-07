namespace PondoCycle.Services.Models;

public class LiteracyModule
{
    public string Id { get; set; } = "";
    public string Title { get; set; } = "";
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "school";
    public string Category { get; set; } = "";
}

public class MemberModuleProgress
{
    public string Id { get; set; } = "";
    public string MemberId { get; set; } = "";
    public string ModuleId { get; set; } = "";
    public string ModuleTitle { get; set; } = "";
    public DateTime CompletedAt { get; set; }
    public int Score { get; set; }
}
