namespace PondoCycle.Services.Models;

public class AlertRule
{
    public string AlertType { get; set; } = "";
    public string Trigger { get; set; } = "";
    public string Recipients { get; set; } = "";
    public string Icon { get; set; } = "notifications";
    public int Priority { get; set; }
}

public class TriggeredAlertEvent
{
    public string Id { get; set; } = "";
    public string RuleType { get; set; } = "";
    public string MemberId { get; set; } = "";
    public string MemberName { get; set; } = "";
    public string CycleId { get; set; } = "";
    public string CycleName { get; set; } = "";
    public string Details { get; set; } = "";
    public DateTime TriggeredAt { get; set; }
    public bool IsResolved { get; set; }
    public DateTime? ResolvedAt { get; set; }
}
