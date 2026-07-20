namespace PondoCycle.Services.Models;

public class PayoutOrder
{
    public string Id { get; set; } = string.Empty;
    public string CycleId { get; set; } = string.Empty;
    public string CycleName { get; set; } = string.Empty;
    public string MemberId { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public int Round { get; set; }
    public int OrderIndex { get; set; }
    public string Status { get; set; } = "pending"; // pending | paid | skipped
    public string AssignmentMethod { get; set; } = "manual"; // spin the wheel | manual | MRI assign
    public string PaymentMethod { get; set; } = ""; // Cash | GCash | Maya
    public DateTime? AssignedAt { get; set; }
    public DateTime? PaidAt { get; set; }
    public DateTime? ReceivedAt { get; set; }
}
