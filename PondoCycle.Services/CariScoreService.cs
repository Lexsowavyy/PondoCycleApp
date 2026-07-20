using PondoCycle.Services.Models;

namespace PondoCycle.Services;

public class CariScoreService
{
    private readonly MockDataService _data;

    public CariScoreService(MockDataService data)
    {
        _data = data;
    }

    public CariResult Compute(string memberId)
    {
        var contributions = _data.Contributions.Where(c => c.MemberId == memberId).ToList();
        var total = contributions.Count;

        if (total == 0)
            return new CariResult { Mri = 0, Level = "No Data" };

        var paid = contributions.Where(c => c.Status == "paid").ToList();
        var totalPaid = paid.Count;

        var pt = CalcPaymentTimeliness(contributions);
        var mc = CalcMissedContributions(total, contributions.Count(c => c.Status == "late"));
        var pc = totalPaid > 0 ? CalcPaymentConsistency(paid) : 0;
        var pp = totalPaid > 0 ? CalcPartialPayments(totalPaid, contributions.Count(c => c.HasInterest)) : 100;

        var mri = (int)Math.Round(0.40 * pt + 0.30 * mc + 0.20 * pc + 0.10 * pp);

        return new CariResult
        {
            Mri = mri,
            Pt = pt,
            Mc = mc,
            Pc = pc,
            Pp = pp,
            Level = GetLevel(mri)
        };
    }

    static int CalcPaymentTimeliness(List<Contribution> contributions)
    {
        if (contributions.Count == 0) return 0;

        var scores = contributions.Select(c =>
        {
            if (c.Status == "pending" && c.DueDate < DateTime.Now)
                return 0;

            if (c.Status == "late" && !c.PaidAt.HasValue)
                return 0;

            if (!c.PaidAt.HasValue)
                return c.Status == "paid" ? 100 : 0;

            var daysLate = (c.PaidAt.Value - c.DueDate).TotalDays;

            if (daysLate <= 0) return 100;
            if (daysLate <= 2) return 80;
            if (daysLate <= 5) return 60;
            if (daysLate <= 7) return 40;
            return 20;
        }).ToList();

        return (int)Math.Round(scores.Average());
    }

    static int CalcMissedContributions(int total, int missed)
    {
        if (total == 0) return 0;
        return (int)Math.Round((1.0 - (double)missed / total) * 100);
    }

    static int CalcPaymentConsistency(List<Contribution> paidContributions)
    {
        if (paidContributions.Count == 0) return 0;
        var onTime = paidContributions.Count(c => c.PaidAt.HasValue && c.PaidAt.Value <= c.DueDate);
        return (int)Math.Round((double)onTime / paidContributions.Count * 100);
    }

    static int CalcPartialPayments(int totalPaid, int partial)
    {
        return (int)Math.Round((1.0 - (double)partial / totalPaid) * 100);
    }

    static string GetLevel(int mri)
    {
        if (mri >= 80) return "Highly Reliable";
        if (mri >= 60) return "Reliable";
        if (mri >= 40) return "Moderate Risk";
        return "High Risk";
    }
}

public class CariResult
{
    public int Mri { get; set; }
    public int Pt { get; set; }
    public int Mc { get; set; }
    public int Pc { get; set; }
    public int Pp { get; set; }
    public string Level { get; set; } = "";
}
