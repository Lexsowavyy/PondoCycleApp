namespace PondoCycle.Services.Models;

public class JoinRequest
{
    public string Id { get; set; } = string.Empty;
    public string CustomerId { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string HandlerId { get; set; } = string.Empty;
    public string Employment { get; set; } = string.Empty;
    public decimal Income { get; set; }
    public string IdType { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string Status { get; set; } = "pending"; // pending | approved | rejected
    public DateTime SubmittedAt { get; set; }
}
