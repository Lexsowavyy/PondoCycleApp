namespace PondoCycle.Services.Models;

public class PublicGroup
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string HandlerId { get; set; } = string.Empty;
    public string HandlerName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal ContributionAmount { get; set; }
    public int TotalRounds { get; set; }
    public int MembersCount { get; set; }
    public int SlotsAvailable { get; set; }
    public string Status { get; set; } = "open"; // open | closed | full
    public bool IsPromoted { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Location { get; set; } = string.Empty;
    public string CycleFrequency { get; set; } = "weekly"; // weekly | biweekly | monthly
}
