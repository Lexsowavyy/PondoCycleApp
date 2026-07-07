using PondoCycle.Services.Models;

namespace PondoCycle.Services;

public class MockDataService
{
    public List<Handler> Handlers { get; private set; } = new();
    public List<Member> Members { get; private set; } = new();
    public List<Cycle> Cycles { get; private set; } = new();
    public List<Contribution> Contributions { get; private set; } = new();
    public List<PublicGroup> PublicGroups { get; private set; } = new();
    public List<CustomerPayment> CustomerPayments { get; private set; } = new();
    public List<PayoutOrder> PayoutOrders { get; private set; } = new();
    public List<Invite> Invites { get; private set; } = new();
    public List<BehavioralAlert> BehavioralAlerts { get; private set; } = new();
    public List<LiteracyModule> LiteracyModules { get; private set; } = new();
    public List<MemberModuleProgress> MemberModuleProgress { get; private set; } = new();
    public List<Nudge> Nudges { get; private set; } = new();

    public Handler? CurrentHandler { get; set; }
    public Member? CurrentMember { get; set; }

    public MockDataService()
    {
        SeedData();
    }

    public string GenerateInviteCode()
    {
        var chars = "ABCDEFGHJKLMNPQRSTUVWXYZ23456789";
        var code = new char[8];
        for (int i = 0; i < 8; i++)
            code[i] = chars[Random.Shared.Next(chars.Length)];
        return "PC-" + new string(code);
    }

    public List<PayoutOrder> GetPayoutQueue(string cycleId)
    {
        return PayoutOrders
            .Where(p => p.CycleId == cycleId)
            .OrderBy(p => p.OrderIndex)
            .ToList();
    }

    public List<PayoutOrder> GetPendingPayouts(string cycleId)
    {
        return PayoutOrders
            .Where(p => p.CycleId == cycleId && p.Status == "pending")
            .OrderBy(p => p.OrderIndex)
            .ToList();
    }

    public void SeedPayoutOrders(string cycleId)
    {
        var cycle = Cycles.FirstOrDefault(c => c.Id == cycleId);
        if (cycle == null) return;

        var existing = PayoutOrders.Where(p => p.CycleId == cycleId).ToList();
        if (existing.Count > 0) return;

        var members = Members.ToList();

        if (cycle.PayoutMethod == "random")
        {
            var shuffled = members.OrderBy(_ => Random.Shared.Next()).ToList();
            for (int i = 0; i < shuffled.Count; i++)
            {
                PayoutOrders.Add(new PayoutOrder
                {
                    Id = "po_" + Guid.NewGuid().ToString("N")[..8],
                    CycleId = cycleId,
                    CycleName = cycle.Name,
                    MemberId = shuffled[i].Id,
                    MemberName = shuffled[i].FullName,
                    Round = i + 1,
                    OrderIndex = i + 1,
                    Status = i == 0 ? "pending" : "pending",
                    AssignmentMethod = "random",
                    AssignedAt = DateTime.Now
                });
            }
        }
        else
        {
            for (int i = 0; i < members.Count; i++)
            {
                PayoutOrders.Add(new PayoutOrder
                {
                    Id = "po_" + Guid.NewGuid().ToString("N")[..8],
                    CycleId = cycleId,
                    CycleName = cycle.Name,
                    MemberId = members[i].Id,
                    MemberName = members[i].FullName,
                    Round = i + 1,
                    OrderIndex = i + 1,
                    Status = "pending",
                    AssignmentMethod = cycle.PayoutMethod,
                    AssignedAt = DateTime.Now
                });
            }
        }

        cycle.PayoutConfigured = true;
    }

    public void AssignPayoutManual(string cycleId, string memberId, int round)
    {
        var cycle = Cycles.FirstOrDefault(c => c.Id == cycleId);
        if (cycle == null) return;

        var member = Members.FirstOrDefault(m => m.Id == memberId);
        if (member == null) return;

        var maxOrder = PayoutOrders
            .Where(p => p.CycleId == cycleId)
            .DefaultIfEmpty()
            .Max(p => p?.OrderIndex ?? 0);

        PayoutOrders.Add(new PayoutOrder
        {
            Id = "po_" + Guid.NewGuid().ToString("N")[..8],
            CycleId = cycleId,
            CycleName = cycle.Name,
            MemberId = memberId,
            MemberName = member.FullName,
            Round = round,
            OrderIndex = maxOrder + 1,
            Status = "pending",
            AssignmentMethod = "manual",
            AssignedAt = DateTime.Now
        });

        cycle.PayoutConfigured = true;
    }

    public void MarkPayoutPaid(string payoutId)
    {
        var payout = PayoutOrders.FirstOrDefault(p => p.Id == payoutId);
        if (payout != null)
        {
            payout.Status = "paid";
            payout.PaidAt = DateTime.Now;
        }
    }

    public int GetNextPayoutRound(string cycleId)
    {
        var paid = PayoutOrders.Count(p => p.CycleId == cycleId && p.Status == "paid");
        return paid + 1;
    }

    private void SeedData()
    {
        Handlers = new List<Handler>
        {
            new Handler
            {
                Id = "h1",
                FullName = "Marco Villanueva",
                Phone = "09171234567",
                Email = "marco@pondocycle.com",
                PasswordHash = "demo",
                IsVerified = true,
                ActiveCycles = 3,
                TotalMembers = 24,
                TotalFundsPooled = 156000,
                CreatedAt = DateTime.Now.AddMonths(-6)
            }
        };

        Members = new List<Member>
        {
            new Member { Id = "m1", FullName = "Sofia Bautista", Phone = "09181234567", Email = "sofia@email.com", PasswordHash = "demo", IsVerified = true, ReliabilityScore = 92, TotalPaid = 18000, TotalPending = 2000, TotalLate = 0, SavingsGoal = 50000, CreatedAt = DateTime.Now.AddMonths(-4) },
            new Member { Id = "m2", FullName = "Juan Dela Cruz", Phone = "09191234567", Email = "juan@email.com", PasswordHash = "demo", IsVerified = true, ReliabilityScore = 85, TotalPaid = 15000, TotalPending = 3000, TotalLate = 1000, SavingsGoal = 30000, CreatedAt = DateTime.Now.AddMonths(-3) },
            new Member { Id = "m3", FullName = "Maria Santos", Phone = "09201234567", Email = "maria@email.com", PasswordHash = "demo", IsVerified = true, ReliabilityScore = 78, TotalPaid = 12000, TotalPending = 4000, TotalLate = 2000, SavingsGoal = 25000, CreatedAt = DateTime.Now.AddMonths(-5) },
            new Member { Id = "m4", FullName = "Pedro Gonzales", Phone = "09211234567", Email = "pedro@email.com", PasswordHash = "demo", IsVerified = true, ReliabilityScore = 95, TotalPaid = 20000, TotalPending = 1000, TotalLate = 0, SavingsGoal = 60000, CreatedAt = DateTime.Now.AddMonths(-2) },
            new Member { Id = "m5", FullName = "Ana Reyes", Phone = "09221234567", Email = "ana@email.com", PasswordHash = "demo", IsVerified = true, ReliabilityScore = 70, TotalPaid = 8000, TotalPending = 5000, TotalLate = 3000, SavingsGoal = 20000, CreatedAt = DateTime.Now.AddMonths(-6) },
            new Member { Id = "m6", FullName = "Carlo Mendoza", Phone = "09231234567", Email = "carlo@email.com", PasswordHash = "demo", IsVerified = true, ReliabilityScore = 88, TotalPaid = 16000, TotalPending = 2000, TotalLate = 500, SavingsGoal = 40000, CreatedAt = DateTime.Now.AddMonths(-3) },
            new Member { Id = "m7", FullName = "Lisa Torres", Phone = "09241234567", Email = "lisa@email.com", PasswordHash = "demo", IsVerified = true, ReliabilityScore = 45, TotalPaid = 4000, TotalPending = 8000, TotalLate = 5000, SavingsGoal = 15000, CreatedAt = DateTime.Now.AddMonths(-1) },
            new Member { Id = "m8", FullName = "Jake Fernandez", Phone = "09251234567", Email = "jake@email.com", PasswordHash = "demo", IsVerified = true, ReliabilityScore = 60, TotalPaid = 6000, TotalPending = 6000, TotalLate = 4000, SavingsGoal = 10000, CreatedAt = DateTime.Now.AddMonths(-2) },
            new Member { Id = "m9", FullName = "Tia Santos", Phone = "09181234001", Email = "tia@gmail.com", PasswordHash = "Tia*23", IsVerified = true, ReliabilityScore = 80, TotalPaid = 0, TotalPending = 0, TotalLate = 0, SavingsGoal = 20000, CreatedAt = DateTime.Now.AddMonths(-1) }
        };

        Cycles = new List<Cycle>
        {
            new Cycle { Id = "c1", Name = "Barangay Paluwagan", HandlerId = "h1", HandlerName = "Marco Villanueva", ContributionAmount = 2000, TotalRounds = 10, CurrentRound = 4, Status = "active", StartDate = DateTime.Now.AddMonths(-3), MemberCount = 8, TotalFund = 16000, Description = "Weekly community paluwagan for Barangay 123", Frequency = "weekly", IsClosedGroup = true, InviteCode = "PC-BARANGAY1", PayoutMethod = "random", PayoutConfigured = true },
            new Cycle { Id = "c2", Name = "Market Vendors", HandlerId = "h1", HandlerName = "Marco Villanueva", ContributionAmount = 5000, TotalRounds = 8, CurrentRound = 2, Status = "active", StartDate = DateTime.Now.AddMonths(-1), MemberCount = 6, TotalFund = 30000, Description = "Bi-monthly cycle for market vendors", Frequency = "biweekly", IsClosedGroup = true, InviteCode = "PC-MARKET1", PayoutMethod = "random", PayoutConfigured = true },
            new Cycle { Id = "c3", Name = "Office Friends", HandlerId = "h1", HandlerName = "Marco Villanueva", ContributionAmount = 1500, TotalRounds = 12, CurrentRound = 12, Status = "completed", StartDate = DateTime.Now.AddMonths(-6), EndDate = DateTime.Now.AddDays(-7), MemberCount = 5, TotalFund = 7500, Description = "Completed office paluwagan cycle", Frequency = "monthly", IsClosedGroup = true, InviteCode = "PC-OFFICE1", PayoutMethod = "manual", PayoutConfigured = true }
        };

        Contributions = new List<Contribution>
        {
            new Contribution { Id = "ct1", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m1", MemberName = "Sofia Bautista", Amount = 2000, Round = 4, Status = "paid", PaidAt = DateTime.Now.AddDays(-1), DueDate = DateTime.Now.AddDays(-1), PaymentMethod = "GCash", PaymentMode = "online", LoggedBy = "member" },
            new Contribution { Id = "ct2", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m2", MemberName = "Juan Dela Cruz", Amount = 2000, Round = 4, Status = "paid", PaidAt = DateTime.Now.AddDays(-2), DueDate = DateTime.Now.AddDays(-1), PaymentMethod = "Maya", PaymentMode = "online", LoggedBy = "member" },
            new Contribution { Id = "ct3", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m3", MemberName = "Maria Santos", Amount = 2000, Round = 4, Status = "pending", DueDate = DateTime.Now.AddDays(-1), LoggedBy = "system" },
            new Contribution { Id = "ct4", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m4", MemberName = "Pedro Gonzales", Amount = 2000, Round = 4, Status = "paid", PaidAt = DateTime.Now, DueDate = DateTime.Now.AddDays(-1), PaymentMethod = "GCash", PaymentMode = "online", LoggedBy = "member" },
            new Contribution { Id = "ct5", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m5", MemberName = "Ana Reyes", Amount = 2000, Round = 4, Status = "pending", DueDate = DateTime.Now.AddDays(-3), LoggedBy = "system" },
            new Contribution { Id = "ct6", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m6", MemberName = "Carlo Mendoza", Amount = 2000, Round = 4, Status = "paid", PaidAt = DateTime.Now.AddDays(-4), DueDate = DateTime.Now.AddDays(-1), PaymentMethod = "Maya", PaymentMode = "online", LoggedBy = "member" },
            new Contribution { Id = "ct7", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m7", MemberName = "Lisa Torres", Amount = 2000, Round = 4, Status = "late", DueDate = DateTime.Now.AddDays(-7), HasInterest = true, InterestAmount = 40, LoggedBy = "system" },
            new Contribution { Id = "ct8", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m8", MemberName = "Jake Fernandez", Amount = 2000, Round = 4, Status = "late", DueDate = DateTime.Now.AddDays(-5), HasInterest = true, InterestAmount = 40, LoggedBy = "system" },
            new Contribution { Id = "ct9", CycleId = "c2", CycleName = "Market Vendors", MemberId = "m1", MemberName = "Sofia Bautista", Amount = 5000, Round = 2, Status = "paid", PaidAt = DateTime.Now.AddDays(-3), DueDate = DateTime.Now.AddDays(-2), PaymentMethod = "GCash", PaymentMode = "online", LoggedBy = "member" },
            new Contribution { Id = "ct10", CycleId = "c2", CycleName = "Market Vendors", MemberId = "m3", MemberName = "Maria Santos", Amount = 5000, Round = 2, Status = "late", DueDate = DateTime.Now.AddDays(-2), LoggedBy = "system" },
            new Contribution { Id = "ct11", CycleId = "c2", CycleName = "Market Vendors", MemberId = "m6", MemberName = "Carlo Mendoza", Amount = 5000, Round = 2, Status = "paid", PaidAt = DateTime.Now.AddDays(-1), DueDate = DateTime.Now.AddDays(-2), PaymentMethod = "Maya", PaymentMode = "online", LoggedBy = "member" },
            new Contribution { Id = "ct12", CycleId = "c3", CycleName = "Office Friends", MemberId = "m2", MemberName = "Juan Dela Cruz", Amount = 1500, Round = 12, Status = "paid", PaidAt = DateTime.Now.AddDays(-10), DueDate = DateTime.Now.AddDays(-10), PaymentMethod = "GCash", PaymentMode = "online", LoggedBy = "member" }
        };

        PublicGroups = new List<PublicGroup>
        {
            new PublicGroup { Id = "pg1", Name = "Community Paluwagan", HandlerId = "h1", HandlerName = "Marco Villanueva", Description = "Join our community paluwagan! Weekly contributions, fair rotation.", ContributionAmount = 2000, TotalRounds = 10, MembersCount = 8, SlotsAvailable = 2, Status = "open", IsPromoted = true, CreatedAt = DateTime.Now.AddMonths(-3), Location = "Metro Manila", CycleFrequency = "weekly" },
            new PublicGroup { Id = "pg2", Name = "Small Business Circle", HandlerId = "h1", HandlerName = "Marco Villanueva", Description = "For small business owners. Higher contributions, bigger payouts.", ContributionAmount = 5000, TotalRounds = 8, MembersCount = 6, SlotsAvailable = 4, Status = "open", IsPromoted = true, CreatedAt = DateTime.Now.AddMonths(-1), Location = "Quezon City", CycleFrequency = "biweekly" },
            new PublicGroup { Id = "pg3", Name = "Neighborhood Savers", HandlerId = "h1", HandlerName = "Marco Villanueva", Description = "Low commitment paluwagan for daily workers.", ContributionAmount = 500, TotalRounds = 15, MembersCount = 10, SlotsAvailable = 0, Status = "full", IsPromoted = false, CreatedAt = DateTime.Now.AddMonths(-2), Location = "Pasig", CycleFrequency = "weekly" },
            new PublicGroup { Id = "pg4", Name = "Office Staff Pool", HandlerId = "h1", HandlerName = "Marco Villanueva", Description = "Exclusive for office employees in the BPO sector.", ContributionAmount = 3000, TotalRounds = 6, MembersCount = 5, SlotsAvailable = 3, Status = "open", IsPromoted = false, CreatedAt = DateTime.Now.AddMonths(-1), Location = "Makati", CycleFrequency = "monthly" },
            new PublicGroup { Id = "pg5", Name = "Senior Citizens Plan", HandlerId = "h1", HandlerName = "Marco Villanueva", Description = "Special paluwagan for senior citizens with flexible terms.", ContributionAmount = 1000, TotalRounds = 12, MembersCount = 4, SlotsAvailable = 6, Status = "open", IsPromoted = false, CreatedAt = DateTime.Now.AddMonths(-4), Location = "Manila", CycleFrequency = "weekly" }
        };

        CustomerPayments = new List<CustomerPayment>
        {
            new CustomerPayment { Id = "cp1", MemberId = "m1", MemberName = "Sofia Bautista", GroupId = "c1", GroupName = "Barangay Paluwagan", HandlerId = "h1", HandlerName = "Marco Villanueva", Amount = 2000, Status = "paid", DueDate = DateTime.Now.AddDays(-1), PaidAt = DateTime.Now.AddDays(-1), Round = 4, PaymentMethod = "GCash" },
            new CustomerPayment { Id = "cp2", MemberId = "m2", MemberName = "Juan Dela Cruz", GroupId = "c1", GroupName = "Barangay Paluwagan", HandlerId = "h1", HandlerName = "Marco Villanueva", Amount = 2000, Status = "paid", DueDate = DateTime.Now.AddDays(-1), PaidAt = DateTime.Now.AddDays(-2), Round = 4, PaymentMethod = "Maya" },
            new CustomerPayment { Id = "cp3", MemberId = "m3", MemberName = "Maria Santos", GroupId = "c1", GroupName = "Barangay Paluwagan", HandlerId = "h1", HandlerName = "Marco Villanueva", Amount = 2000, Status = "pending", DueDate = DateTime.Now.AddDays(-1), Round = 4 },
            new CustomerPayment { Id = "cp4", MemberId = "m4", MemberName = "Pedro Gonzales", GroupId = "c1", GroupName = "Barangay Paluwagan", HandlerId = "h1", HandlerName = "Marco Villanueva", Amount = 2000, Status = "paid", DueDate = DateTime.Now.AddDays(-1), PaidAt = DateTime.Now, Round = 4, PaymentMethod = "GCash" },
            new CustomerPayment { Id = "cp5", MemberId = "m5", MemberName = "Ana Reyes", GroupId = "c1", GroupName = "Barangay Paluwagan", HandlerId = "h1", HandlerName = "Marco Villanueva", Amount = 2000, Status = "pending", DueDate = DateTime.Now.AddDays(-3), Round = 4 },
            new CustomerPayment { Id = "cp6", MemberId = "m7", MemberName = "Lisa Torres", GroupId = "c1", GroupName = "Barangay Paluwagan", HandlerId = "h1", HandlerName = "Marco Villanueva", Amount = 2000, Status = "pending", DueDate = DateTime.Now.AddDays(-7), Round = 4, HasLateInterest = true, InterestAmount = 40 },
            new CustomerPayment { Id = "cp7", MemberId = "m8", MemberName = "Jake Fernandez", GroupId = "c1", GroupName = "Barangay Paluwagan", HandlerId = "h1", HandlerName = "Marco Villanueva", Amount = 2000, Status = "pending", DueDate = DateTime.Now.AddDays(-5), Round = 4, HasLateInterest = true, InterestAmount = 40 }
        };

        PayoutOrders = new List<PayoutOrder>
        {
            new PayoutOrder { Id = "po1", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m4", MemberName = "Pedro Gonzales", Round = 1, OrderIndex = 1, Status = "paid", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddMonths(-3), PaidAt = DateTime.Now.AddMonths(-3).AddDays(7) },
            new PayoutOrder { Id = "po2", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m1", MemberName = "Sofia Bautista", Round = 2, OrderIndex = 2, Status = "paid", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddMonths(-2).AddDays(10), PaidAt = DateTime.Now.AddMonths(-2).AddDays(17) },
            new PayoutOrder { Id = "po3", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m6", MemberName = "Carlo Mendoza", Round = 3, OrderIndex = 3, Status = "paid", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddMonths(-1).AddDays(20), PaidAt = DateTime.Now.AddMonths(-1).AddDays(27) },
            new PayoutOrder { Id = "po4", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m2", MemberName = "Juan Dela Cruz", Round = 4, OrderIndex = 4, Status = "pending", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddDays(-1) },
            new PayoutOrder { Id = "po5", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m3", MemberName = "Maria Santos", Round = 5, OrderIndex = 5, Status = "pending", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddDays(-1) },
            new PayoutOrder { Id = "po6", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m5", MemberName = "Ana Reyes", Round = 6, OrderIndex = 6, Status = "pending", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddDays(-1) },
            new PayoutOrder { Id = "po7", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m7", MemberName = "Lisa Torres", Round = 7, OrderIndex = 7, Status = "pending", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddDays(-1) },
            new PayoutOrder { Id = "po8", CycleId = "c1", CycleName = "Barangay Paluwagan", MemberId = "m8", MemberName = "Jake Fernandez", Round = 8, OrderIndex = 8, Status = "pending", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddDays(-1) },
            new PayoutOrder { Id = "po9", CycleId = "c2", CycleName = "Market Vendors", MemberId = "m1", MemberName = "Sofia Bautista", Round = 1, OrderIndex = 1, Status = "paid", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddMonths(-1), PaidAt = DateTime.Now.AddMonths(-1).AddDays(14) },
            new PayoutOrder { Id = "po10", CycleId = "c2", CycleName = "Market Vendors", MemberId = "m3", MemberName = "Maria Santos", Round = 2, OrderIndex = 2, Status = "pending", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddDays(-1) },
            new PayoutOrder { Id = "po11", CycleId = "c2", CycleName = "Market Vendors", MemberId = "m6", MemberName = "Carlo Mendoza", Round = 3, OrderIndex = 3, Status = "pending", AssignmentMethod = "random", AssignedAt = DateTime.Now.AddDays(-1) },
            new PayoutOrder { Id = "po12", CycleId = "c3", CycleName = "Office Friends", MemberId = "m2", MemberName = "Juan Dela Cruz", Round = 1, OrderIndex = 1, Status = "paid", AssignmentMethod = "manual", AssignedAt = DateTime.Now.AddMonths(-6), PaidAt = DateTime.Now.AddMonths(-6).AddDays(30) },
            new PayoutOrder { Id = "po13", CycleId = "c3", CycleName = "Office Friends", MemberId = "m1", MemberName = "Sofia Bautista", Round = 2, OrderIndex = 2, Status = "paid", AssignmentMethod = "manual", AssignedAt = DateTime.Now.AddMonths(-5), PaidAt = DateTime.Now.AddMonths(-5).AddDays(30) },
            new PayoutOrder { Id = "po14", CycleId = "c3", CycleName = "Office Friends", MemberId = "m4", MemberName = "Pedro Gonzales", Round = 3, OrderIndex = 3, Status = "paid", AssignmentMethod = "manual", AssignedAt = DateTime.Now.AddMonths(-4), PaidAt = DateTime.Now.AddMonths(-4).AddDays(30) },
            new PayoutOrder { Id = "po15", CycleId = "c3", CycleName = "Office Friends", MemberId = "m3", MemberName = "Maria Santos", Round = 4, OrderIndex = 4, Status = "paid", AssignmentMethod = "manual", AssignedAt = DateTime.Now.AddMonths(-3), PaidAt = DateTime.Now.AddMonths(-3).AddDays(30) },
        };

        BehavioralAlerts = new List<BehavioralAlert>
        {
            new BehavioralAlert { Id = "ba1", MemberId = "m7", MemberName = "Lisa Torres", CycleId = "c1", CycleName = "Barangay Paluwagan", Type = "reminder", Channel = "sms", Message = "Your contribution of ₱2,000 is due in 3 days.", SentAt = DateTime.Now.AddDays(-10), RespondedAt = null, WasOpened = false },
            new BehavioralAlert { Id = "ba2", MemberId = "m7", MemberName = "Lisa Torres", CycleId = "c1", CycleName = "Barangay Paluwagan", Type = "overdue", Channel = "sms", Message = "Your payment of ₱2,000 is now overdue.", SentAt = DateTime.Now.AddDays(-7), RespondedAt = null, WasOpened = false },
            new BehavioralAlert { Id = "ba3", MemberId = "m7", MemberName = "Lisa Torres", CycleId = "c1", CycleName = "Barangay Paluwagan", Type = "overdue", Channel = "email", Message = "Final notice: Your account is at risk of penalty.", SentAt = DateTime.Now.AddDays(-5), RespondedAt = null, WasOpened = false },
            new BehavioralAlert { Id = "ba4", MemberId = "m8", MemberName = "Jake Fernandez", CycleId = "c1", CycleName = "Barangay Paluwagan", Type = "reminder", Channel = "sms", Message = "Your contribution of ₱2,000 is due soon.", SentAt = DateTime.Now.AddDays(-8), RespondedAt = DateTime.Now.AddDays(-7), ResponseType = "acknowledged", WasOpened = true, ResponseTimeHours = 18 },
            new BehavioralAlert { Id = "ba5", MemberId = "m8", MemberName = "Jake Fernandez", CycleId = "c1", CycleName = "Barangay Paluwagan", Type = "overdue", Channel = "sms", Message = "Payment overdue. Please settle at your earliest.", SentAt = DateTime.Now.AddDays(-5), RespondedAt = null, WasOpened = false },
            new BehavioralAlert { Id = "ba6", MemberId = "m5", MemberName = "Ana Reyes", CycleId = "c1", CycleName = "Barangay Paluwagan", Type = "reminder", Channel = "email", Message = "Upcoming payment reminder for Round 4.", SentAt = DateTime.Now.AddDays(-6), RespondedAt = DateTime.Now.AddDays(-6), ResponseType = "acknowledged", WasOpened = true, ResponseTimeHours = 2 },
            new BehavioralAlert { Id = "ba7", MemberId = "m3", MemberName = "Maria Santos", CycleId = "c1", CycleName = "Barangay Paluwagan", Type = "reminder", Channel = "sms", Message = "Payment of ₱2,000 due tomorrow.", SentAt = DateTime.Now.AddDays(-3), RespondedAt = DateTime.Now.AddDays(-3), ResponseType = "paid", WasOpened = true, ResponseTimeHours = 1 },
            new BehavioralAlert { Id = "ba8", MemberId = "m1", MemberName = "Sofia Bautista", CycleId = "c1", CycleName = "Barangay Paluwagan", Type = "payment_confirmation", Channel = "in-app", Message = "Your payment of ₱2,000 has been confirmed.", SentAt = DateTime.Now.AddDays(-1), RespondedAt = DateTime.Now.AddDays(-1), ResponseType = "acknowledged", WasOpened = true, ResponseTimeHours = 0 },
        };

        LiteracyModules = new List<LiteracyModule>
        {
            new() { Id = "lm1", Title = "Paluwagan 101", Description = "Learn how paluwagan works — the cycle, your role, and how payouts are determined.", Icon = "school", Category = "basics" },
            new() { Id = "lm2", Title = "Smart Saving Habits", Description = "Tips for building consistent saving habits and making your money work harder.", Icon = "savings", Category = "habits" },
            new() { Id = "lm3", Title = "Understanding Interest", Description = "How late fees and interest work in paluwagan cycles — and how to avoid them.", Icon = "calculate", Category = "basics" },
            new() { Id = "lm4", Title = "Goal-Based Saving", Description = "Set meaningful savings goals and track your progress toward them.", Icon = "track_changes", Category = "goals" },
            new() { Id = "lm5", Title = "Managing Cash Flow", Description = "Practical budgeting tips to keep your contributions on track every cycle.", Icon = "account_balance", Category = "habits" },
            new() { Id = "lm6", Title = "Building Community Trust", Description = "Why reliability matters in a paluwagan — for you and your group.", Icon = "diversity_3", Category = "community" },
            new() { Id = "lm7", Title = "Budgeting 101: Making Room for Your Paluwagan", Description = "Simple budgeting tips to ensure you always have room for your contribution.", Icon = "account_balance_wallet", Category = "nudge" },
            new() { Id = "lm8", Title = "After the Payout: How to Stay on Track", Description = "What to do after receiving your payout so you don't fall behind on future contributions.", Icon = "trending_up", Category = "nudge" },
            new() { Id = "lm9", Title = "Understanding Your Financial Health Score", Description = "Learn what your wellness score means and how to improve it over time.", Icon = "monitor_heart", Category = "nudge" },
            new() { Id = "lm10", Title = "What to Do with Your Paluwagan Payout", Description = "Smart ways to use your payout — reinvest, save, or spend wisely.", Icon = "celebration", Category = "nudge" },
            new() { Id = "lm11", Title = "Paluwagan 101: Your Rights and Responsibilities", Description = "Know your rights as a member and your responsibility to the group.", Icon = "gavel", Category = "nudge" },
            new() { Id = "lm12", Title = "Red Flags: How to Avoid Being a Default Risk", Description = "Understand the warning signs of default and how to stay in good standing.", Icon = "flag", Category = "nudge" },
        };

        MemberModuleProgress = new List<MemberModuleProgress>
        {
            new() { Id = "mp1", MemberId = "m1", ModuleId = "lm1", ModuleTitle = "Paluwagan 101", CompletedAt = DateTime.Now.AddMonths(-3), Score = 100 },
            new() { Id = "mp2", MemberId = "m1", ModuleId = "lm2", ModuleTitle = "Smart Saving Habits", CompletedAt = DateTime.Now.AddMonths(-2), Score = 95 },
            new() { Id = "mp3", MemberId = "m1", ModuleId = "lm4", ModuleTitle = "Goal-Based Saving", CompletedAt = DateTime.Now.AddMonths(-1), Score = 90 },
            new() { Id = "mp4", MemberId = "m2", ModuleId = "lm1", ModuleTitle = "Paluwagan 101", CompletedAt = DateTime.Now.AddMonths(-3), Score = 85 },
            new() { Id = "mp5", MemberId = "m2", ModuleId = "lm3", ModuleTitle = "Understanding Interest", CompletedAt = DateTime.Now.AddMonths(-2), Score = 80 },
            new() { Id = "mp6", MemberId = "m3", ModuleId = "lm1", ModuleTitle = "Paluwagan 101", CompletedAt = DateTime.Now.AddMonths(-4), Score = 75 },
            new() { Id = "mp7", MemberId = "m4", ModuleId = "lm1", ModuleTitle = "Paluwagan 101", CompletedAt = DateTime.Now.AddMonths(-2), Score = 100 },
            new() { Id = "mp8", MemberId = "m4", ModuleId = "lm2", ModuleTitle = "Smart Saving Habits", CompletedAt = DateTime.Now.AddMonths(-1), Score = 100 },
            new() { Id = "mp9", MemberId = "m4", ModuleId = "lm4", ModuleTitle = "Goal-Based Saving", CompletedAt = DateTime.Now.AddMonths(-1), Score = 95 },
            new() { Id = "mp10", MemberId = "m4", ModuleId = "lm5", ModuleTitle = "Managing Cash Flow", CompletedAt = DateTime.Now.AddDays(-10), Score = 90 },
            new() { Id = "mp11", MemberId = "m6", ModuleId = "lm1", ModuleTitle = "Paluwagan 101", CompletedAt = DateTime.Now.AddMonths(-2), Score = 90 },
            new() { Id = "mp12", MemberId = "m6", ModuleId = "lm2", ModuleTitle = "Smart Saving Habits", CompletedAt = DateTime.Now.AddDays(-15), Score = 85 },
            new() { Id = "mp13", MemberId = "m8", ModuleId = "lm1", ModuleTitle = "Paluwagan 101", CompletedAt = DateTime.Now.AddMonths(-1), Score = 70 },
        };

        Nudges = new List<Nudge>
        {
            new() { Id = "nd1", MemberId = "m7", Trigger = "Member is consistently late (\u22652x)", ModuleId = "lm7", ModuleTitle = "Budgeting 101: Making Room for Your Paluwagan", Description = "You've had multiple late payments. This micro-lesson can help you budget for your contributions.", TriggeredAt = DateTime.Now.AddDays(-3), IsRead = false, Icon = "account_balance_wallet" },
            new() { Id = "nd2", MemberId = "m7", Trigger = "High-risk score reached", ModuleId = "lm12", ModuleTitle = "Red Flags: How to Avoid Being a Default Risk", Description = "Your risk score is high. Learn how to spot warning signs and protect your standing.", TriggeredAt = DateTime.Now.AddDays(-2), IsRead = false, Icon = "flag" },
            new() { Id = "nd3", MemberId = "m8", Trigger = "Member received payout, next contribution delayed", ModuleId = "lm8", ModuleTitle = "After the Payout: How to Stay on Track", Description = "You received a payout but your next payment is delayed. This module helps you stay consistent.", TriggeredAt = DateTime.Now.AddDays(-5), IsRead = true, IsCompleted = false, Icon = "trending_up" },
            new() { Id = "nd4", MemberId = "m5", Trigger = "Member's wellness score drops", ModuleId = "lm9", ModuleTitle = "Understanding Your Financial Health Score", Description = "Your wellness score has dropped. Understand what it means and how to improve it.", TriggeredAt = DateTime.Now.AddDays(-7), IsRead = true, IsCompleted = false, Icon = "monitor_heart" },
            new() { Id = "nd5", MemberId = "m5", Trigger = "Member is consistently late (\u22652x)", ModuleId = "lm7", ModuleTitle = "Budgeting 101: Making Room for Your Paluwagan", Description = "Late payments can add up. This quick lesson helps you plan ahead.", TriggeredAt = DateTime.Now.AddDays(-4), IsRead = false, Icon = "account_balance_wallet" },
            new() { Id = "nd6", MemberId = "m2", Trigger = "Member nearing end of queue (last 2 slots)", ModuleId = "lm10", ModuleTitle = "What to Do with Your Paluwagan Payout", Description = "You're near the front of the payout queue! Get tips on using your payout wisely.", TriggeredAt = DateTime.Now.AddDays(-1), IsRead = false, Icon = "celebration" },
        };
    }
}
