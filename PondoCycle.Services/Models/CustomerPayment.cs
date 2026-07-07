namespace PondoCycle.Services.Models;

public class CustomerPayment
{
    public string Id { get; set; } = string.Empty;
    public string MemberId { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public string GroupId { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string HandlerId { get; set; } = string.Empty;
    public string HandlerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public string Status { get; set; } = "pending"; // paid | pending | late | processing
    public DateTime DueDate { get; set; }
    public DateTime? PaidAt { get; set; }
    public int Round { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public bool HasLateInterest { get; set; }
    public decimal InterestAmount { get; set; }
}
