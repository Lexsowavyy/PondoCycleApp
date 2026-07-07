namespace PondoCycle.Services.Models;

public class Contribution
{
    public string Id { get; set; } = string.Empty;
    public string CycleId { get; set; } = string.Empty;
    public string CycleName { get; set; } = string.Empty;
    public string MemberId { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public int Round { get; set; }
    public string Status { get; set; } = "pending"; // paid | pending | late
    public DateTime? PaidAt { get; set; }
    public DateTime DueDate { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // GCash | Maya | Cash | Bank Transfer
    public string PaymentMode { get; set; } = string.Empty; // online | over-the-counter | auto-debit
    public bool HasInterest { get; set; }
    public decimal InterestAmount { get; set; }
    public string Notes { get; set; } = string.Empty;
    public string LoggedBy { get; set; } = string.Empty; // handler | member | system
}
