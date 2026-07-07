namespace PondoCycle.Services.Models;

public class PaymentReminder
{
    public string Id { get; set; } = string.Empty;
    public string PaymentId { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime SentAt { get; set; }
    public string Type { get; set; } = string.Empty; // "upcoming" | "overdue"
}
