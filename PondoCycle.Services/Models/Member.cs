namespace PondoCycle.Services.Models;

public class Member
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    public string ProfileImage { get; set; } = string.Empty;
    public int ReliabilityScore { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal TotalPending { get; set; }
    public decimal TotalLate { get; set; }
    public decimal SavingsGoal { get; set; }
    public DateTime CreatedAt { get; set; }
}
