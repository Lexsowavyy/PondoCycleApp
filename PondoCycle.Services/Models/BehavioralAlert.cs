namespace PondoCycle.Services.Models;

public class BehavioralAlert
{
    public string Id { get; set; } = string.Empty;
    public string MemberId { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;
    public string CycleId { get; set; } = string.Empty;
    public string CycleName { get; set; } = string.Empty;
    public string Type { get; set; } = "reminder"; // reminder | overdue | payment_confirmation
    public string Channel { get; set; } = "sms"; // sms | email | in-app
    public string Message { get; set; } = string.Empty;
    public DateTime SentAt { get; set; }
    public DateTime? RespondedAt { get; set; }
    public string ResponseType { get; set; } = ""; // acknowledged | paid | ignored | replied
    public bool WasOpened { get; set; }
    public int ResponseTimeHours { get; set; }
}

public class MemberRiskProfile
{
    public string MemberId { get; set; } = string.Empty;
    public string MemberName { get; set; } = string.Empty;

    public double PaymentTimelinessScore { get; set; }
    public double PartialPaymentFrequencyScore { get; set; }
    public double MissedContributionsScore { get; set; }
    public double PayoutPositionScore { get; set; }
    public double DaysToPayoutRatioScore { get; set; }
    public double CommunicationResponsivenessScore { get; set; }

    public double OverallRiskScore { get; set; }
    public string RiskLevel { get; set; } = "low"; // low | moderate | high | critical
    public string TopRiskFactor { get; set; } = "";
    public string Recommendation { get; set; } = "";

    public int LatePayments { get; set; }
    public int PartialPayments { get; set; }
    public int MissedPayments { get; set; }
    public int TotalAlertsSent { get; set; }
    public int UnrespondedAlerts { get; set; }
    public int PayoutPosition { get; set; }
    public int DaysUntilPayout { get; set; }
    public int TotalContributions { get; set; }
    public double OnTimeRate { get; set; }
}

public static class RiskLevelHelper
{
    public static string GetRiskLevel(double score) => score switch
    {
        >= 70 => "high",
        >= 40 => "moderate",
        _ => "low"
    };

    public static string GetLevelEmoji(string level) => level switch
    {
        "high" => "\uD83D\uDD34",
        "moderate" => "\uD83D\uDFE1",
        _ => "\uD83D\uDFE2"
    };

    public static string GetLevelLabel(string level) => level switch
    {
        "high" => "High Risk (70\u2013100) \u2014 frequent delays or post-payout inactivity, alert triggered",
        "moderate" => "Moderate Risk (40\u201369) \u2014 occasional delays, needs monitoring",
        _ => "Low Risk (0\u201339) \u2014 on track, consistent contributor"
    };
}


