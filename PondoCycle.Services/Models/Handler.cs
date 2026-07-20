namespace PondoCycle.Services.Models;

public class Handler
{
    public string Id { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public bool IsVerified { get; set; }
    public string ProfileImage { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public int ActiveCycles { get; set; }
    public int TotalMembers { get; set; }
    public decimal TotalFundsPooled { get; set; }
    public string DateOfBirth { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string Occupation { get; set; } = string.Empty;
}
