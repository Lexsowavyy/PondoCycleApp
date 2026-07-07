using PondoCycle.Services.Models;

namespace PondoCycle.Services;

public class WellnessService
{
    private readonly MockDataService _data;

    public WellnessService(MockDataService data)
    {
        _data = data;
    }

    public WellnessScore ComputeWellness(string memberId)
    {
        var member = _data.Members.FirstOrDefault(m => m.Id == memberId);
        if (member == null)
        {
            return new WellnessScore
            {
                MemberId = memberId,
                OverallWellness = 50,
                TopStrength = "N/A",
                GrowthArea = "N/A",
                Tip = "Complete your profile to get a wellness score."
            };
        }

        var contributions = _data.Contributions.Where(c => c.MemberId == memberId).ToList();
        var total = contributions.Count;
        var paid = contributions.Count(c => c.Status == "paid");
        var late = contributions.Count(c => c.Status == "late");

        double paymentDiscipline = total > 0 ? (double)paid / total * 100 : 50;
        double commitmentStability = Math.Min(100, paymentDiscipline + 10);
        double recoveryRate = late > 0 ? Math.Min(100, (double)paid / (paid + late) * 100) : 85;
        double engagementLevel = Math.Min(100, total * 15);
        double goalAlignment = member.SavingsGoal > 0 ? Math.Min(100, 70) : 50;

        var overall = (paymentDiscipline * 0.3 + commitmentStability * 0.2 + recoveryRate * 0.2 + engagementLevel * 0.15 + goalAlignment * 0.15);

        return new WellnessScore
        {
            MemberId = memberId,
            MemberName = member.FullName,
            PaymentDiscipline = Math.Round(paymentDiscipline, 1),
            CommitmentStability = Math.Round(commitmentStability, 1),
            RecoveryRate = Math.Round(recoveryRate, 1),
            EngagementLevel = Math.Round(engagementLevel, 1),
            GoalAlignment = Math.Round(goalAlignment, 1),
            OverallWellness = Math.Round(overall, 1),
            TopStrength = overall >= 70 ? "Payment Discipline" : "Commitment",
            GrowthArea = overall < 60 ? "Payment consistency" : "Engagement",
            Tip = overall >= 70 ? "Keep up the great work!" : overall >= 40 ? "Try to stay consistent with payments." : "Focus on building payment habits."
        };
    }
}
