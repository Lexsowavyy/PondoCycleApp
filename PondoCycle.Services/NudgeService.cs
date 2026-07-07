using PondoCycle.Services.Models;

namespace PondoCycle.Services;

public class NudgeService
{
    private readonly MockDataService _data;
    private readonly RiskAnalysisService _risk;
    private readonly WellnessService _wellness;

    public NudgeService(MockDataService data, RiskAnalysisService risk, WellnessService wellness)
    {
        _data = data;
        _risk = risk;
        _wellness = wellness;
    }

    public List<NudgeTrigger> GetNudgeTriggers()
    {
        return new List<NudgeTrigger>
        {
            new() { Condition = "Member is consistently late (\u22652x)", ModuleId = "lm7", ModuleTitle = "Budgeting 101: Making Room for Your Paluwagan", Description = "You've had multiple late payments. This micro-lesson can help you budget for your contributions.", Icon = "account_balance_wallet" },
            new() { Condition = "Member received payout, next contribution delayed", ModuleId = "lm8", ModuleTitle = "After the Payout: How to Stay on Track", Description = "You received a payout but your next payment is delayed. This module helps you stay consistent.", Icon = "trending_up" },
            new() { Condition = "Member's wellness score drops", ModuleId = "lm9", ModuleTitle = "Understanding Your Financial Health Score", Description = "Your wellness score has dropped. Understand what it means and how to improve it.", Icon = "monitor_heart" },
            new() { Condition = "Member nearing end of queue (last 2 slots)", ModuleId = "lm10", ModuleTitle = "What to Do with Your Paluwagan Payout", Description = "You're near the front of the payout queue! Get tips on using your payout wisely.", Icon = "celebration" },
            new() { Condition = "First-time member onboarding", ModuleId = "lm11", ModuleTitle = "Paluwagan 101: Your Rights and Responsibilities", Description = "Welcome! Learn your rights as a member and your responsibility to the group.", Icon = "gavel" },
            new() { Condition = "High-risk score reached", ModuleId = "lm12", ModuleTitle = "Red Flags: How to Avoid Being a Default Risk", Description = "Your risk score is high. Learn how to spot warning signs and protect your standing.", Icon = "flag" },
        };
    }

    public List<Nudge> EvaluateNudges(string memberId)
    {
        var member = _data.Members.FirstOrDefault(m => m.Id == memberId);
        if (member == null) return new List<Nudge>();

        var newNudges = new List<Nudge>();
        var existing = _data.Nudges.Where(n => n.MemberId == memberId).ToList();

        // 1. Consistently late (\u22652 late contributions)
        var lateCount = _data.Contributions.Count(c => c.MemberId == memberId && c.Status == "late");
        if (lateCount >= 2 && !existing.Any(n => n.ModuleId == "lm7" && !n.IsCompleted))
        {
            newNudges.Add(CreateNudge(memberId, "lm7", "Member is consistently late (\u22652x)", "Budgeting 101: Making Room for Your Paluwagan", "account_balance_wallet", "You've had multiple late payments. This micro-lesson can help you budget for your contributions."));
        }

        // 2. Received payout, next contribution delayed
        var paidPayouts = _data.PayoutOrders.Where(p => p.MemberId == memberId && p.Status == "paid").ToList();
        foreach (var payout in paidPayouts)
        {
            var postPayoutContribs = _data.Contributions
                .Where(c => c.MemberId == memberId && c.CycleId == payout.CycleId && c.DueDate > payout.PaidAt && c.Status == "late")
                .ToList();
            if (postPayoutContribs.Any() && !existing.Any(n => n.ModuleId == "lm8" && n.TriggeredAt > payout.PaidAt))
            {
                newNudges.Add(CreateNudge(memberId, "lm8", "Member received payout, next contribution delayed", "After the Payout: How to Stay on Track", "trending_up", "You received a payout but your next payment is delayed. This module helps you stay consistent."));
                break;
            }
        }

        // 3. Wellness score dropped (compute and compare with previous - simulate with low score)
        var wellness = _wellness.ComputeWellness(memberId);
        if (wellness.OverallWellness < 40 && !existing.Any(n => n.ModuleId == "lm9" && !n.IsCompleted))
        {
            newNudges.Add(CreateNudge(memberId, "lm9", "Member's wellness score drops", "Understanding Your Financial Health Score", "monitor_heart", "Your wellness score has dropped. Understand what it means and how to improve it."));
        }

        // 4. Nearing end of queue (last 2 slots)
        var pendingPayouts = _data.PayoutOrders
            .Where(p => p.MemberId == memberId && p.Status == "pending")
            .OrderBy(p => p.OrderIndex)
            .ToList();
        foreach (var payout in pendingPayouts)
        {
            var totalInCycle = _data.PayoutOrders.Count(p => p.CycleId == payout.CycleId && p.Status == "pending");
            if (totalInCycle > 0)
            {
                var positionFromEnd = totalInCycle - payout.OrderIndex + 1;
                if (positionFromEnd <= 2 && !existing.Any(n => n.ModuleId == "lm10" && !n.IsCompleted))
                {
                    newNudges.Add(CreateNudge(memberId, "lm10", "Member nearing end of queue (last 2 slots)", "What to Do with Your Paluwagan Payout", "celebration", "You're near the front of the payout queue! Get tips on using your payout wisely."));
                    break;
                }
            }
        }

        // 5. First-time member (onboarding - within 30 days of creation)
        var daysSinceCreated = (DateTime.Now - member.CreatedAt).TotalDays;
        if (daysSinceCreated <= 30 && !existing.Any(n => n.ModuleId == "lm11"))
        {
            newNudges.Add(CreateNudge(memberId, "lm11", "First-time member onboarding", "Paluwagan 101: Your Rights and Responsibilities", "gavel", "Welcome! Learn your rights as a member and your responsibility to the group."));
        }

        // 6. High-risk score reached
        var profile = _risk.ComputeProfile(memberId);
        if (profile.OverallRiskScore >= 70 && !existing.Any(n => n.ModuleId == "lm12" && !n.IsCompleted))
        {
            newNudges.Add(CreateNudge(memberId, "lm12", "High-risk score reached", "Red Flags: How to Avoid Being a Default Risk", "flag", "Your risk score is high. Learn how to spot warning signs and protect your standing."));
        }

        if (newNudges.Any())
        {
            _data.Nudges.AddRange(newNudges);
        }

        return newNudges;
    }

    public List<Nudge> GetPendingNudges(string memberId)
    {
        return _data.Nudges
            .Where(n => n.MemberId == memberId && !n.IsRead && !n.IsCompleted)
            .OrderByDescending(n => n.TriggeredAt)
            .ToList();
    }

    public List<Nudge> GetCompletedNudges(string memberId)
    {
        return _data.Nudges
            .Where(n => n.MemberId == memberId && (n.IsRead || n.IsCompleted))
            .OrderByDescending(n => n.TriggeredAt)
            .ToList();
    }

    public void MarkNudgeRead(string nudgeId)
    {
        var nudge = _data.Nudges.FirstOrDefault(n => n.Id == nudgeId);
        if (nudge != null) nudge.IsRead = true;
    }

    public void MarkNudgeCompleted(string nudgeId)
    {
        var nudge = _data.Nudges.FirstOrDefault(n => n.Id == nudgeId);
        if (nudge != null)
        {
            nudge.IsCompleted = true;
            nudge.IsRead = true;
            nudge.CompletedAt = DateTime.Now;

            // Also mark the corresponding module as completed
            if (!string.IsNullOrEmpty(nudge.ModuleId) && !string.IsNullOrEmpty(nudge.MemberId))
            {
                var existing = _data.MemberModuleProgress
                    .FirstOrDefault(mp => mp.MemberId == nudge.MemberId && mp.ModuleId == nudge.ModuleId);
                if (existing == null)
                {
                    _data.MemberModuleProgress.Add(new MemberModuleProgress
                    {
                        Id = "mp_" + Guid.NewGuid().ToString("N")[..8],
                        MemberId = nudge.MemberId,
                        ModuleId = nudge.ModuleId,
                        ModuleTitle = nudge.ModuleTitle,
                        CompletedAt = DateTime.Now,
                        Score = 85,
                    });
                }
            }
        }
    }

    private Nudge CreateNudge(string memberId, string moduleId, string trigger, string title, string icon, string desc)
    {
        return new Nudge
        {
            Id = "nd_" + Guid.NewGuid().ToString("N")[..8],
            MemberId = memberId,
            Trigger = trigger,
            ModuleId = moduleId,
            ModuleTitle = title,
            Description = desc,
            TriggeredAt = DateTime.Now,
            IsRead = false,
            IsCompleted = false,
            Icon = icon,
        };
    }
}
