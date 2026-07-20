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
    public string IdType { get; set; } = string.Empty;
    public string IdNumber { get; set; } = string.Empty;
    public string IdSelfieUrl { get; set; } = string.Empty;
    public string IdFrontUrl { get; set; } = string.Empty;
    public string IdBackUrl { get; set; } = string.Empty;
    public string Purpose { get; set; } = string.Empty;
    public string Occupation { get; set; } = string.Empty;
    public string MonthlyIncome { get; set; } = string.Empty;
    public string FacebookUrl { get; set; } = string.Empty;
    public string EmergencyContactName { get; set; } = string.Empty;
    public string EmergencyContactPhone { get; set; } = string.Empty;
    public string EmergencyContactRelation { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string DateOfBirth { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}
