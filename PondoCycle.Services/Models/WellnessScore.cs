namespace PondoCycle.Services.Models;

public class WellnessScore
{
    public string MemberId { get; set; } = "";
    public string MemberName { get; set; } = "";
    public double PaymentDiscipline { get; set; }
    public double CommitmentStability { get; set; }
    public double RecoveryRate { get; set; }
    public double EngagementLevel { get; set; }
    public double GoalAlignment { get; set; }
    public double OverallWellness { get; set; }
    public string TopStrength { get; set; } = "";
    public string GrowthArea { get; set; } = "";
    public string Tip { get; set; } = "";

    public static string GetLevel(double score) => score switch
    {
        >= 80 => "thriving",
        >= 60 => "building",
        >= 40 => "developing",
        _ => "starting"
    };

    public static string GetLevelLabel(double score) => score switch
    {
        >= 80 => "Thriving",
        >= 60 => "Building",
        >= 40 => "Developing",
        _ => "Starting Out"
    };

    public static string GetLevelEmoji(double score) => score switch
    {
        >= 80 => "\U0001F31F",
        >= 60 => "\U0001F331",
        >= 40 => "\U0001F4AA",
        _ => "\U0001F30E"
    };
}
