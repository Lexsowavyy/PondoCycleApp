namespace PondoCycle.Services.Models;

public class Nudge
{
    public string Id { get; set; } = "";
    public string MemberId { get; set; } = "";
    public string Trigger { get; set; } = "";
    public string ModuleId { get; set; } = "";
    public string ModuleTitle { get; set; } = "";
    public string Description { get; set; } = "";
    public DateTime TriggeredAt { get; set; }
    public bool IsRead { get; set; }
    public bool IsCompleted { get; set; }
    public DateTime? CompletedAt { get; set; }
    public string Icon { get; set; } = "lightbulb";
}

public class NudgeTrigger
{
    public string Condition { get; set; } = "";
    public string ModuleId { get; set; } = "";
    public string ModuleTitle { get; set; } = "";
    public string Description { get; set; } = "";
    public string Icon { get; set; } = "lightbulb";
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
