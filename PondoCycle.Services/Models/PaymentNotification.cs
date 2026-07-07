namespace PondoCycle.Services.Models;

public enum PaymentMethod { GCash, Maya }
public enum PaymentStatus { Processing, Confirmed }

public class PaymentNotification
{
    public string Id { get; set; } = string.Empty;
    public string PaymentId { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public string GroupName { get; set; } = string.Empty;
    public string HandlerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public PaymentMethod Method { get; set; }
    public DateTime PaidAt { get; set; }
    public PaymentStatus Status { get; set; }
}
