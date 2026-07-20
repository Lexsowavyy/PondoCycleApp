namespace PondoCycle.Services.Models;

public class SubscriptionPlan
{
    public string Id { get; set; } = "";
    public string Name { get; set; } = "";
    public decimal Price { get; set; }
    public string Billing { get; set; } = ""; // monthly, yearly
    public string Description { get; set; } = "";
    public List<string> Features { get; set; } = new();
    public string Color { get; set; } = "";
    public bool IsPopular { get; set; }
}

public class UserSubscription
{
    public string Id { get; set; } = "";
    public string UserId { get; set; } = "";
    public string UserName { get; set; } = "";
    public string UserEmail { get; set; } = "";
    public string UserType { get; set; } = ""; // handler, member
    public string PlanId { get; set; } = "";
    public string PlanName { get; set; } = "";
    public string Status { get; set; } = ""; // active, trialing, cancelled, expired
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public DateTime? TrialEndsAt { get; set; }
    public decimal Price { get; set; }
    public string Billing { get; set; } = "";
    public string PaymentMethod { get; set; } = "";
}
