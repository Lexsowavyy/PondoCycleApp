using PondoCycle.Services.Models;

namespace PondoCycle.Services;

public class RiskAnalysisService
{
    private readonly MockDataService _data;
    private readonly List<TriggeredAlertEvent> _triggeredAlerts = new();

    public RiskAnalysisService(MockDataService data)
    {
        _data = data;
    }

    public IReadOnlyList<TriggeredAlertEvent> TriggeredAlertEvents => _triggeredAlerts.AsReadOnly();

    public MemberRiskProfile ComputeProfile(string memberId)
    {
        var member = _data.Members.FirstOrDefault(m => m.Id == memberId);
        if (member == null)
        {
            return new MemberRiskProfile
            {
                MemberId = memberId,
                OverallRiskScore = 0,
                RiskLevel = "low"
            };
        }

        var contributions = _data.Contributions.Where(c => c.MemberId == memberId).ToList();
        var total = contributions.Count;
        var late = contributions.Count(c => c.Status == "late");
        var pending = contributions.Count(c => c.Status == "pending");
        var paid = contributions.Count(c => c.Status == "paid");

        double lateRatio = total > 0 ? (double)late / total * 100 : 0;
        double pendingRatio = total > 0 ? (double)pending / total * 100 : 0;
        double onTimeRate = total > 0 ? (double)paid / total * 100 : 0;

        double overall = lateRatio * 0.35 + pendingRatio * 0.20 + (100 - onTimeRate) * 0.25;
        overall = Math.Max(0, Math.Min(100, overall));

        string level = overall switch
        {
            >= 70 => "high",
            >= 40 => "moderate",
            _ => "low"
        };

        return new MemberRiskProfile
        {
            MemberId = memberId,
            MemberName = member.FullName,
            OverallRiskScore = Math.Round(overall, 1),
            RiskLevel = level,
            PaymentTimelinessScore = Math.Round(100 - lateRatio, 1),
            MissedContributionsScore = Math.Round(pendingRatio, 1),
            LatePayments = late,
            MissedPayments = pending,
            TotalContributions = total,
            OnTimeRate = Math.Round(onTimeRate, 1)
        };
    }

    public List<MemberRiskProfile> GetHighRiskMembers(double threshold = 60)
    {
        return _data.Members.Select(m => ComputeProfile(m.Id))
            .Where(p => p.OverallRiskScore >= threshold)
            .OrderByDescending(p => p.OverallRiskScore)
            .ToList();
    }

    public Dictionary<string, int> GetRiskDistribution()
    {
        var dist = new Dictionary<string, int>
        {
            { "low", 0 }, { "moderate", 0 }, { "high", 0 }, { "critical", 0 }
        };

        foreach (var member in _data.Members)
        {
            var profile = ComputeProfile(member.Id);
            var key = profile.RiskLevel;
            if (dist.ContainsKey(key)) dist[key]++;
        }

        return dist;
    }

    public List<AlertRule> GetAlertRules()
    {
        return new List<AlertRule>
        {
            new() { AlertType = "Late Payment", Trigger = "Payment overdue by 3+ days", Recipients = "Member, Handler", Icon = "warning", Priority = 1 },
            new() { AlertType = "High Risk Score", Trigger = "Risk score >= 70", Recipients = "Handler", Icon = "gpp_maybe", Priority = 1 },
            new() { AlertType = "Missed Payment", Trigger = "No payment after due date", Recipients = "Member, Handler", Icon = "block", Priority = 2 },
            new() { AlertType = "Payout Released", Trigger = "Payout completed", Recipients = "Member", Icon = "payments", Priority = 3 },
            new() { AlertType = "New Member", Trigger = "Member joined cycle", Recipients = "Handler", Icon = "person_add", Priority = 3 },
        };
    }

    public List<TriggeredAlertEvent> GetActiveTriggeredAlerts()
    {
        return _triggeredAlerts.Where(a => !a.IsResolved).OrderByDescending(a => a.TriggeredAt).ToList();
    }

    public void EvaluateTriggers()
    {
        foreach (var member in _data.Members)
        {
            var profile = ComputeProfile(member.Id);
            if (profile.OverallRiskScore >= 70)
            {
                _triggeredAlerts.Add(new TriggeredAlertEvent
                {
                    Id = "ta_" + Guid.NewGuid().ToString("N")[..8],
                    RuleType = "High Risk Score",
                    MemberId = member.Id,
                    MemberName = member.FullName,
                    Details = $"Risk score reached {profile.OverallRiskScore}",
                    TriggeredAt = DateTime.Now
                });
            }
        }
    }

    public void ResolveTriggeredAlert(string alertId)
    {
        var alert = _triggeredAlerts.FirstOrDefault(a => a.Id == alertId);
        if (alert != null)
        {
            alert.IsResolved = true;
            alert.ResolvedAt = DateTime.Now;
        }
    }
}
