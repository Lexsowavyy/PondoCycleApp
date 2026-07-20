namespace PondoCycle.Services.Models;

public class Invite
{
    public string Id { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string HandlerId { get; set; } = string.Empty;
    public string CycleId { get; set; } = string.Empty;
    public string CycleName { get; set; } = string.Empty;
    public string? MemberId { get; set; }
    public string Status { get; set; } = "pending"; // pending | accepted | rejected | expired
    public string IdType { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public DateTime? AcceptedAt { get; set; }
    public DateTime ExpiresAt { get; set; }
    public string Notes { get; set; } = string.Empty;
}
