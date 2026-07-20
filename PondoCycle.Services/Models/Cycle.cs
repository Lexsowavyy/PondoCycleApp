namespace PondoCycle.Services.Models;

public class Cycle
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string HandlerId { get; set; } = string.Empty;
    public string HandlerName { get; set; } = string.Empty;
    public decimal ContributionAmount { get; set; }
    public int TotalRounds { get; set; }
    public int CurrentRound { get; set; }
    public string Status { get; set; } = "active"; // active | completed | pending
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public int MemberCount { get; set; }
    public decimal TotalFund { get; set; }
    public string Description { get; set; } = string.Empty;

    public string Frequency { get; set; } = "weekly"; // weekly | biweekly | monthly
    public bool IsClosedGroup { get; set; } = true;
    public string InviteCode { get; set; } = string.Empty;
    public string PayoutMethod { get; set; } = "spin the wheel"; // spin the wheel | manual | MRI assign
    public bool PayoutConfigured { get; set; }
    public string ProductType { get; set; } = "cash"; // cash | things
    public string CashPhotoBase64 { get; set; } = string.Empty;
}
