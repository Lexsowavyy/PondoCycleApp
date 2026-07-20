-- ============================================================
-- PondoCycle Database Schema for SQL Server (SSMS)
-- Generated from model classes
-- ============================================================

-- ============================================================
-- 1. USER MANAGEMENT TABLES
-- ============================================================

-- Super Admin accounts
CREATE TABLE SuperAdmins (
    Id            NVARCHAR(50)   NOT NULL PRIMARY KEY,
    FullName      NVARCHAR(200)  NOT NULL,
    Email         NVARCHAR(200)  NOT NULL,
    PasswordHash  NVARCHAR(500)  NOT NULL
);

-- Handler accounts
CREATE TABLE Handlers (
    Id              NVARCHAR(50)   NOT NULL PRIMARY KEY,
    FullName        NVARCHAR(200)  NOT NULL,
    Phone           NVARCHAR(50)   NOT NULL,
    Email           NVARCHAR(200)  NOT NULL,
    PasswordHash    NVARCHAR(500)  NOT NULL,
    IsVerified      BIT            NOT NULL DEFAULT 0,
    ProfileImage    NVARCHAR(500)  NOT NULL DEFAULT '',
    CreatedAt       DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    ActiveCycles    INT            NOT NULL DEFAULT 0,
    TotalMembers    INT            NOT NULL DEFAULT 0,
    TotalFundsPooled DECIMAL(18,2) NOT NULL DEFAULT 0,
    DateOfBirth     NVARCHAR(50)   NOT NULL DEFAULT '',
    Address         NVARCHAR(500)  NOT NULL DEFAULT '',
    Occupation      NVARCHAR(200)  NOT NULL DEFAULT ''
);

-- Member accounts
CREATE TABLE Members (
    Id                      NVARCHAR(50)   NOT NULL PRIMARY KEY,
    FullName                NVARCHAR(200)  NOT NULL,
    Phone                   NVARCHAR(50)   NOT NULL,
    Email                   NVARCHAR(200)  NOT NULL,
    PasswordHash            NVARCHAR(500)  NOT NULL,
    IsVerified              BIT            NOT NULL DEFAULT 0,
    ProfileImage            NVARCHAR(500)  NOT NULL DEFAULT '',
    ReliabilityScore        INT            NOT NULL DEFAULT 0,
    TotalPaid               DECIMAL(18,2)  NOT NULL DEFAULT 0,
    TotalPending            DECIMAL(18,2)  NOT NULL DEFAULT 0,
    TotalLate               DECIMAL(18,2)  NOT NULL DEFAULT 0,
    SavingsGoal             DECIMAL(18,2)  NOT NULL DEFAULT 0,
    CreatedAt               DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    IdType                  NVARCHAR(100)  NOT NULL DEFAULT '',
    IdNumber                NVARCHAR(100)  NOT NULL DEFAULT '',
    IdSelfieUrl             NVARCHAR(500)  NOT NULL DEFAULT '',
    IdFrontUrl              NVARCHAR(500)  NOT NULL DEFAULT '',
    IdBackUrl               NVARCHAR(500)  NOT NULL DEFAULT '',
    Purpose                 NVARCHAR(500)  NOT NULL DEFAULT '',
    Occupation              NVARCHAR(200)  NOT NULL DEFAULT '',
    MonthlyIncome           NVARCHAR(100)  NOT NULL DEFAULT '',
    FacebookUrl             NVARCHAR(500)  NOT NULL DEFAULT '',
    EmergencyContactName    NVARCHAR(200)  NOT NULL DEFAULT '',
    EmergencyContactPhone   NVARCHAR(50)   NOT NULL DEFAULT '',
    EmergencyContactRelation NVARCHAR(100) NOT NULL DEFAULT '',
    Location                NVARCHAR(200)  NOT NULL DEFAULT '',
    DateOfBirth             NVARCHAR(50)   NOT NULL DEFAULT '',
    Address                 NVARCHAR(500)  NOT NULL DEFAULT ''
);

-- Join requests from prospective members
CREATE TABLE JoinRequests (
    Id           NVARCHAR(50)   NOT NULL PRIMARY KEY,
    CustomerId   NVARCHAR(50)   NOT NULL,
    CustomerName NVARCHAR(200)  NOT NULL,
    GroupId      NVARCHAR(50)   NOT NULL,
    GroupName    NVARCHAR(200)  NOT NULL,
    HandlerId    NVARCHAR(50)   NOT NULL,
    Employment   NVARCHAR(200)  NOT NULL DEFAULT '',
    Income       DECIMAL(18,2)  NOT NULL DEFAULT 0,
    IdType       NVARCHAR(100)  NOT NULL DEFAULT '',
    Purpose      NVARCHAR(500)  NOT NULL DEFAULT '',
    Status       NVARCHAR(20)   NOT NULL DEFAULT 'pending' CHECK (Status IN ('pending','approved','rejected')),
    SubmittedAt  DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (HandlerId) REFERENCES Handlers(Id)
);

-- Invites sent to prospective members
CREATE TABLE Invites (
    Id          NVARCHAR(50)   NOT NULL PRIMARY KEY,
    Code        NVARCHAR(50)   NOT NULL,
    FullName    NVARCHAR(200)  NOT NULL,
    Email       NVARCHAR(200)  NOT NULL,
    Phone       NVARCHAR(50)   NOT NULL,
    HandlerId   NVARCHAR(50)   NOT NULL,
    CycleId     NVARCHAR(50)   NOT NULL,
    CycleName   NVARCHAR(200)  NOT NULL DEFAULT '',
    MemberId    NVARCHAR(50)   NULL,
    Status      NVARCHAR(20)   NOT NULL DEFAULT 'pending' CHECK (Status IN ('pending','accepted','rejected','expired')),
    IdType      NVARCHAR(100)  NOT NULL DEFAULT '',
    IdNumber    NVARCHAR(100)  NOT NULL DEFAULT '',
    SentAt      DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    AcceptedAt  DATETIME2      NULL,
    ExpiresAt   DATETIME2      NOT NULL,
    Notes       NVARCHAR(1000) NOT NULL DEFAULT '',
    FOREIGN KEY (HandlerId) REFERENCES Handlers(Id),
    FOREIGN KEY (CycleId) REFERENCES Cycles(Id)
);

-- ============================================================
-- 2. CYCLE MANAGEMENT TABLES
-- ============================================================

CREATE TABLE Cycles (
    Id                 NVARCHAR(50)   NOT NULL PRIMARY KEY,
    Name               NVARCHAR(200)  NOT NULL,
    HandlerId          NVARCHAR(50)   NOT NULL,
    HandlerName        NVARCHAR(200)  NOT NULL DEFAULT '',
    ContributionAmount DECIMAL(18,2)  NOT NULL DEFAULT 0,
    TotalRounds        INT            NOT NULL DEFAULT 0,
    CurrentRound       INT            NOT NULL DEFAULT 0,
    Status             NVARCHAR(20)   NOT NULL DEFAULT 'active' CHECK (Status IN ('active','completed','pending')),
    StartDate          DATETIME2      NOT NULL,
    EndDate            DATETIME2      NULL,
    MemberCount        INT            NOT NULL DEFAULT 0,
    TotalFund          DECIMAL(18,2)  NOT NULL DEFAULT 0,
    Description        NVARCHAR(1000) NOT NULL DEFAULT '',
    Frequency          NVARCHAR(20)   NOT NULL DEFAULT 'weekly' CHECK (Frequency IN ('weekly','biweekly','monthly')),
    IsClosedGroup      BIT            NOT NULL DEFAULT 1,
    InviteCode         NVARCHAR(50)   NOT NULL DEFAULT '',
    PayoutMethod       NVARCHAR(50)   NOT NULL DEFAULT 'spin the wheel' CHECK (PayoutMethod IN ('spin the wheel','manual','MRI assign')),
    PayoutConfigured   BIT            NOT NULL DEFAULT 0,
    ProductType        NVARCHAR(20)   NOT NULL DEFAULT 'cash' CHECK (ProductType IN ('cash','things')),
    CashPhotoBase64    NVARCHAR(MAX)  NOT NULL DEFAULT '',
    FOREIGN KEY (HandlerId) REFERENCES Handlers(Id)
);

-- Public groups listed on marketplace
CREATE TABLE PublicGroups (
    Id                 NVARCHAR(50)   NOT NULL PRIMARY KEY,
    Name               NVARCHAR(200)  NOT NULL,
    HandlerId          NVARCHAR(50)   NOT NULL,
    HandlerName        NVARCHAR(200)  NOT NULL DEFAULT '',
    Description        NVARCHAR(1000) NOT NULL DEFAULT '',
    ContributionAmount DECIMAL(18,2)  NOT NULL DEFAULT 0,
    TotalRounds        INT            NOT NULL DEFAULT 0,
    MembersCount       INT            NOT NULL DEFAULT 0,
    SlotsAvailable     INT            NOT NULL DEFAULT 0,
    Status             NVARCHAR(20)   NOT NULL DEFAULT 'open' CHECK (Status IN ('open','closed','full')),
    IsPromoted         BIT            NOT NULL DEFAULT 0,
    CreatedAt          DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    Location           NVARCHAR(200)  NOT NULL DEFAULT '',
    CycleFrequency     NVARCHAR(20)   NOT NULL DEFAULT 'weekly' CHECK (CycleFrequency IN ('weekly','biweekly','monthly')),
    FOREIGN KEY (HandlerId) REFERENCES Handlers(Id)
);

-- Contributions (payments made by members)
CREATE TABLE Contributions (
    Id             NVARCHAR(50)   NOT NULL PRIMARY KEY,
    CycleId        NVARCHAR(50)   NOT NULL,
    CycleName      NVARCHAR(200)  NOT NULL DEFAULT '',
    MemberId       NVARCHAR(50)   NOT NULL,
    MemberName     NVARCHAR(200)  NOT NULL DEFAULT '',
    Amount         DECIMAL(18,2)  NOT NULL DEFAULT 0,
    Round          INT            NOT NULL DEFAULT 0,
    Status         NVARCHAR(20)   NOT NULL DEFAULT 'pending' CHECK (Status IN ('paid','pending','late')),
    PaidAt         DATETIME2      NULL,
    DueDate        DATETIME2      NOT NULL,
    PaymentMethod  NVARCHAR(50)   NOT NULL DEFAULT '' CHECK (PaymentMethod IN ('GCash','Maya','Cash','Bank Transfer','')),
    PaymentMode    NVARCHAR(50)   NOT NULL DEFAULT '' CHECK (PaymentMode IN ('online','over-the-counter','auto-debit','')),
    HasInterest    BIT            NOT NULL DEFAULT 0,
    InterestAmount DECIMAL(18,2)  NOT NULL DEFAULT 0,
    Notes          NVARCHAR(1000) NOT NULL DEFAULT '',
    LoggedBy       NVARCHAR(20)   NOT NULL DEFAULT '' CHECK (LoggedBy IN ('handler','member','system','')),
    FOREIGN KEY (CycleId) REFERENCES Cycles(Id),
    FOREIGN KEY (MemberId) REFERENCES Members(Id)
);

-- Customer payments (member-facing payment records)
CREATE TABLE CustomerPayments (
    Id              NVARCHAR(50)   NOT NULL PRIMARY KEY,
    MemberId        NVARCHAR(50)   NOT NULL,
    MemberName      NVARCHAR(200)  NOT NULL DEFAULT '',
    GroupId         NVARCHAR(50)   NOT NULL,
    GroupName       NVARCHAR(200)  NOT NULL DEFAULT '',
    HandlerId       NVARCHAR(50)   NOT NULL,
    HandlerName     NVARCHAR(200)  NOT NULL DEFAULT '',
    Amount          DECIMAL(18,2)  NOT NULL DEFAULT 0,
    Status          NVARCHAR(20)   NOT NULL DEFAULT 'pending' CHECK (Status IN ('paid','pending','late','processing')),
    DueDate         DATETIME2      NOT NULL,
    PaidAt          DATETIME2      NULL,
    Round           INT            NOT NULL DEFAULT 0,
    PaymentMethod   NVARCHAR(50)   NOT NULL DEFAULT '',
    HasLateInterest BIT            NOT NULL DEFAULT 0,
    InterestAmount  DECIMAL(18,2)  NOT NULL DEFAULT 0,
    FOREIGN KEY (MemberId) REFERENCES Members(Id),
    FOREIGN KEY (GroupId) REFERENCES Cycles(Id),
    FOREIGN KEY (HandlerId) REFERENCES Handlers(Id)
);

-- ============================================================
-- 3. PAYOUT MANAGEMENT TABLES
-- ============================================================

CREATE TABLE PayoutOrders (
    Id               NVARCHAR(50)   NOT NULL PRIMARY KEY,
    CycleId          NVARCHAR(50)   NOT NULL,
    CycleName        NVARCHAR(200)  NOT NULL DEFAULT '',
    MemberId         NVARCHAR(50)   NOT NULL,
    MemberName       NVARCHAR(200)  NOT NULL DEFAULT '',
    Round            INT            NOT NULL DEFAULT 0,
    OrderIndex       INT            NOT NULL DEFAULT 0,
    Status           NVARCHAR(20)   NOT NULL DEFAULT 'pending' CHECK (Status IN ('pending','paid','skipped')),
    AssignmentMethod NVARCHAR(50)   NOT NULL DEFAULT 'manual' CHECK (AssignmentMethod IN ('spin the wheel','manual','MRI assign')),
    PaymentMethod    NVARCHAR(50)   NOT NULL DEFAULT '' CHECK (PaymentMethod IN ('Cash','GCash','Maya','')),
    AssignedAt       DATETIME2      NULL,
    PaidAt           DATETIME2      NULL,
    ReceivedAt       DATETIME2      NULL,
    FOREIGN KEY (CycleId) REFERENCES Cycles(Id),
    FOREIGN KEY (MemberId) REFERENCES Members(Id)
);

-- ============================================================
-- 4. SUBSCRIPTION MANAGEMENT TABLES
-- ============================================================

CREATE TABLE SubscriptionPlans (
    Id          NVARCHAR(50)   NOT NULL PRIMARY KEY,
    Name        NVARCHAR(200)  NOT NULL,
    Price       DECIMAL(18,2)  NOT NULL DEFAULT 0,
    Billing     NVARCHAR(20)   NOT NULL DEFAULT '' CHECK (Billing IN ('monthly','yearly','free','')),
    Description NVARCHAR(1000) NOT NULL DEFAULT '',
    Color       NVARCHAR(50)   NOT NULL DEFAULT '',
    IsPopular   BIT            NOT NULL DEFAULT 0
);

-- Plan features (many-to-many from SubscriptionPlans)
CREATE TABLE SubscriptionPlanFeatures (
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    PlanId   NVARCHAR(50)  NOT NULL,
    Feature  NVARCHAR(500) NOT NULL,
    FOREIGN KEY (PlanId) REFERENCES SubscriptionPlans(Id) ON DELETE CASCADE
);

CREATE TABLE UserSubscriptions (
    Id            NVARCHAR(50)   NOT NULL PRIMARY KEY,
    UserId        NVARCHAR(50)   NOT NULL,
    UserName      NVARCHAR(200)  NOT NULL DEFAULT '',
    UserEmail     NVARCHAR(200)  NOT NULL DEFAULT '',
    UserType      NVARCHAR(20)   NOT NULL DEFAULT '' CHECK (UserType IN ('handler','member','')),
    PlanId        NVARCHAR(50)   NOT NULL,
    PlanName      NVARCHAR(200)  NOT NULL DEFAULT '',
    Status        NVARCHAR(20)   NOT NULL DEFAULT '' CHECK (Status IN ('active','trialing','cancelled','expired','')),
    StartDate     DATETIME2      NOT NULL,
    EndDate       DATETIME2      NULL,
    TrialEndsAt   DATETIME2      NULL,
    Price         DECIMAL(18,2)  NOT NULL DEFAULT 0,
    Billing       NVARCHAR(20)   NOT NULL DEFAULT '',
    PaymentMethod NVARCHAR(50)   NOT NULL DEFAULT '',
    FOREIGN KEY (PlanId) REFERENCES SubscriptionPlans(Id)
);

-- ============================================================
-- 5. ALERT & NUDGE MANAGEMENT TABLES
-- ============================================================

CREATE TABLE BehavioralAlerts (
    Id                NVARCHAR(50)   NOT NULL PRIMARY KEY,
    MemberId          NVARCHAR(50)   NOT NULL,
    MemberName        NVARCHAR(200)  NOT NULL DEFAULT '',
    CycleId           NVARCHAR(50)   NOT NULL,
    CycleName         NVARCHAR(200)  NOT NULL DEFAULT '',
    Type              NVARCHAR(50)   NOT NULL DEFAULT 'reminder' CHECK (Type IN ('reminder','overdue','payment_confirmation')),
    Channel           NVARCHAR(20)   NOT NULL DEFAULT 'sms' CHECK (Channel IN ('sms','email','in-app')),
    Message           NVARCHAR(1000) NOT NULL DEFAULT '',
    SentAt            DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    RespondedAt       DATETIME2      NULL,
    ResponseType      NVARCHAR(50)   NOT NULL DEFAULT '' CHECK (ResponseType IN ('acknowledged','paid','ignored','replied','')),
    WasOpened         BIT            NOT NULL DEFAULT 0,
    ResponseTimeHours INT            NOT NULL DEFAULT 0,
    FOREIGN KEY (MemberId) REFERENCES Members(Id),
    FOREIGN KEY (CycleId) REFERENCES Cycles(Id)
);

CREATE TABLE Nudges (
    Id          NVARCHAR(50)   NOT NULL PRIMARY KEY,
    MemberId    NVARCHAR(50)   NOT NULL,
    Trigger     NVARCHAR(500)  NOT NULL DEFAULT '',
    ModuleId    NVARCHAR(50)   NOT NULL DEFAULT '',
    ModuleTitle NVARCHAR(200)  NOT NULL DEFAULT '',
    Description NVARCHAR(1000) NOT NULL DEFAULT '',
    TriggeredAt DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    IsRead      BIT            NOT NULL DEFAULT 0,
    IsCompleted BIT            NOT NULL DEFAULT 0,
    CompletedAt DATETIME2      NULL,
    Icon        NVARCHAR(50)   NOT NULL DEFAULT 'lightbulb',
    FOREIGN KEY (MemberId) REFERENCES Members(Id)
);

CREATE TABLE MemberModuleProgress (
    Id          NVARCHAR(50)  NOT NULL PRIMARY KEY,
    MemberId    NVARCHAR(50)  NOT NULL,
    ModuleId    NVARCHAR(50)  NOT NULL DEFAULT '',
    ModuleTitle NVARCHAR(200) NOT NULL DEFAULT '',
    CompletedAt DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
    Score       INT           NOT NULL DEFAULT 0,
    FOREIGN KEY (MemberId) REFERENCES Members(Id)
);

CREATE TABLE AlertRules (
    Id         INT IDENTITY(1,1) PRIMARY KEY,
    AlertType  NVARCHAR(200) NOT NULL DEFAULT '',
    Trigger    NVARCHAR(500) NOT NULL DEFAULT '',
    Recipients NVARCHAR(500) NOT NULL DEFAULT '',
    Icon       NVARCHAR(50)  NOT NULL DEFAULT 'notifications',
    Priority   INT           NOT NULL DEFAULT 0
);

CREATE TABLE TriggeredAlertEvents (
    Id          NVARCHAR(50)  NOT NULL PRIMARY KEY,
    RuleType    NVARCHAR(200) NOT NULL DEFAULT '',
    MemberId    NVARCHAR(50)  NOT NULL DEFAULT '',
    MemberName  NVARCHAR(200) NOT NULL DEFAULT '',
    CycleId     NVARCHAR(50)  NOT NULL DEFAULT '',
    CycleName   NVARCHAR(200) NOT NULL DEFAULT '',
    Details     NVARCHAR(MAX) NOT NULL DEFAULT '',
    TriggeredAt DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
    IsResolved  BIT           NOT NULL DEFAULT 0,
    ResolvedAt  DATETIME2     NULL,
    FOREIGN KEY (MemberId) REFERENCES Members(Id)
);

CREATE TABLE PaymentReminders (
    Id         NVARCHAR(50)  NOT NULL PRIMARY KEY,
    PaymentId  NVARCHAR(50)  NOT NULL,
    MemberName NVARCHAR(200) NOT NULL DEFAULT '',
    GroupName  NVARCHAR(200) NOT NULL DEFAULT '',
    Amount     DECIMAL(18,2) NOT NULL DEFAULT 0,
    DueDate    DATETIME2     NOT NULL,
    SentAt     DATETIME2     NOT NULL DEFAULT GETUTCDATE(),
    Type       NVARCHAR(20)  NOT NULL DEFAULT '' CHECK (Type IN ('upcoming','overdue',''))
);

CREATE TABLE PaymentNotifications (
    Id          NVARCHAR(50)  NOT NULL PRIMARY KEY,
    PaymentId   NVARCHAR(50)  NOT NULL,
    MemberName  NVARCHAR(200) NOT NULL DEFAULT '',
    GroupName   NVARCHAR(200) NOT NULL DEFAULT '',
    HandlerName NVARCHAR(200) NOT NULL DEFAULT '',
    Amount      DECIMAL(18,2) NOT NULL DEFAULT 0,
    Method      NVARCHAR(20)  NOT NULL DEFAULT '' CHECK (Method IN ('GCash','Maya','')),
    PaidAt      DATETIME2     NOT NULL,
    Status      NVARCHAR(20)  NOT NULL DEFAULT '' CHECK (Status IN ('Processing','Confirmed',''))
);

-- ============================================================
-- 6. RISK PROFILE TABLE
-- ============================================================

CREATE TABLE MemberRiskProfiles (
    Id                           INT IDENTITY(1,1) PRIMARY KEY,
    MemberId                     NVARCHAR(50)   NOT NULL,
    MemberName                   NVARCHAR(200)  NOT NULL DEFAULT '',
    PaymentTimelinessScore       FLOAT          NOT NULL DEFAULT 0,
    PartialPaymentFrequencyScore FLOAT          NOT NULL DEFAULT 0,
    MissedContributionsScore     FLOAT          NOT NULL DEFAULT 0,
    PayoutPositionScore          FLOAT          NOT NULL DEFAULT 0,
    DaysToPayoutRatioScore       FLOAT          NOT NULL DEFAULT 0,
    CommunicationResponsivenessScore FLOAT      NOT NULL DEFAULT 0,
    OverallRiskScore             FLOAT          NOT NULL DEFAULT 0,
    RiskLevel                    NVARCHAR(20)   NOT NULL DEFAULT 'low' CHECK (RiskLevel IN ('low','moderate','high','critical')),
    TopRiskFactor                NVARCHAR(200)  NOT NULL DEFAULT '',
    Recommendation               NVARCHAR(1000) NOT NULL DEFAULT '',
    LatePayments                 INT            NOT NULL DEFAULT 0,
    PartialPayments              INT            NOT NULL DEFAULT 0,
    MissedPayments               INT            NOT NULL DEFAULT 0,
    TotalAlertsSent              INT            NOT NULL DEFAULT 0,
    UnrespondedAlerts            INT            NOT NULL DEFAULT 0,
    PayoutPosition               INT            NOT NULL DEFAULT 0,
    DaysUntilPayout              INT            NOT NULL DEFAULT 0,
    TotalContributions           INT            NOT NULL DEFAULT 0,
    OnTimeRate                   FLOAT          NOT NULL DEFAULT 0,
    CalculatedAt                 DATETIME2      NOT NULL DEFAULT GETUTCDATE(),
    FOREIGN KEY (MemberId) REFERENCES Members(Id)
);

-- ============================================================
-- 7. NOTIFICATION EVENTS TABLE
-- ============================================================

CREATE TABLE NotifEvents (
    Id          NVARCHAR(50)  NOT NULL PRIMARY KEY,
    Icon        NVARCHAR(50)  NOT NULL DEFAULT '',
    Color       NVARCHAR(50)  NOT NULL DEFAULT '',
    Title       NVARCHAR(500) NOT NULL DEFAULT '',
    Description NVARCHAR(MAX) NOT NULL DEFAULT '',
    Time        NVARCHAR(50)  NOT NULL DEFAULT '',
    IsRead      BIT           NOT NULL DEFAULT 0,
    Target      NVARCHAR(20)  NOT NULL DEFAULT '' CHECK (Target IN ('member','handler',''))
);

-- ============================================================
-- 8. CARI SCORE RESULT TABLE
-- ============================================================

CREATE TABLE CariResults (
    Id        INT IDENTITY(1,1) PRIMARY KEY,
    MemberId  NVARCHAR(50)  NOT NULL,
    Mri       INT           NOT NULL DEFAULT 0,
    Pt        INT           NOT NULL DEFAULT 0,
    Mc        INT           NOT NULL DEFAULT 0,
    Pc        INT           NOT NULL DEFAULT 0,
    Pp        INT           NOT NULL DEFAULT 0,
    Level     NVARCHAR(20)  NOT NULL DEFAULT '',
    FOREIGN KEY (MemberId) REFERENCES Members(Id)
);

-- ============================================================
-- 9. INDEXES FOR PERFORMANCE
-- ============================================================

-- Handlers
CREATE INDEX IX_Handlers_Email ON Handlers(Email);
CREATE INDEX IX_Handlers_IsVerified ON Handlers(IsVerified);

-- Members
CREATE INDEX IX_Members_Email ON Members(Email);
CREATE INDEX IX_Members_IsVerified ON Members(IsVerified);
CREATE INDEX IX_Members_ReliabilityScore ON Members(ReliabilityScore);

-- Cycles
CREATE INDEX IX_Cycles_HandlerId ON Cycles(HandlerId);
CREATE INDEX IX_Cycles_Status ON Cycles(Status);

-- Contributions
CREATE INDEX IX_Contributions_CycleId ON Contributions(CycleId);
CREATE INDEX IX_Contributions_MemberId ON Contributions(MemberId);
CREATE INDEX IX_Contributions_Status ON Contributions(Status);
CREATE INDEX IX_Contributions_PaidAt ON Contributions(PaidAt);

-- CustomerPayments
CREATE INDEX IX_CustomerPayments_MemberId ON CustomerPayments(MemberId);
CREATE INDEX IX_CustomerPayments_GroupId ON CustomerPayments(GroupId);
CREATE INDEX IX_CustomerPayments_Status ON CustomerPayments(Status);

-- PayoutOrders
CREATE INDEX IX_PayoutOrders_CycleId ON PayoutOrders(CycleId);
CREATE INDEX IX_PayoutOrders_MemberId ON PayoutOrders(MemberId);
CREATE INDEX IX_PayoutOrders_Status ON PayoutOrders(Status);

-- UserSubscriptions
CREATE INDEX IX_UserSubscriptions_UserId ON UserSubscriptions(UserId);
CREATE INDEX IX_UserSubscriptions_Status ON UserSubscriptions(Status);

-- BehavioralAlerts
CREATE INDEX IX_BehavioralAlerts_MemberId ON BehavioralAlerts(MemberId);
CREATE INDEX IX_BehavioralAlerts_Type ON BehavioralAlerts(Type);

-- Nudges
CREATE INDEX IX_Nudges_MemberId ON Nudges(MemberId);

-- MemberRiskProfiles
CREATE INDEX IX_MemberRiskProfiles_MemberId ON MemberRiskProfiles(MemberId);

-- PublicGroups
CREATE INDEX IX_PublicGroups_Status ON PublicGroups(Status);
CREATE INDEX IX_PublicGroups_HandlerId ON PublicGroups(HandlerId);

-- ============================================================
-- 10. SAMPLE SEED DATA
-- ============================================================

-- Super Admin
INSERT INTO SuperAdmins (Id, FullName, Email, PasswordHash)
VALUES ('sa1', 'Super Admin', 'superadmin@gmail.com', 'Spadmin*23');

-- Handlers
INSERT INTO Handlers (Id, FullName, Phone, Email, PasswordHash, IsVerified, ActiveCycles, TotalMembers, TotalFundsPooled, CreatedAt)
VALUES ('h1', 'Marco Villanueva', '09171234567', 'marco@pondocycle.com', 'demo', 1, 3, 24, 156000, DATEADD(MONTH, -6, GETUTCDATE()));
INSERT INTO Handlers (Id, FullName, Phone, Email, PasswordHash, IsVerified, ActiveCycles, TotalMembers, TotalFundsPooled, CreatedAt)
VALUES ('h2', 'Alexandra Marie', '09181234568', 'alexandra@gmail.com', 'Alexa*23', 1, 2, 12, 85000, DATEADD(MONTH, -4, GETUTCDATE()));

-- Members
INSERT INTO Members (Id, FullName, Phone, Email, PasswordHash, IsVerified, ReliabilityScore, TotalPaid, TotalPending, TotalLate, SavingsGoal, CreatedAt)
VALUES ('m1', 'Sofia Bautista', '09181234567', 'sofia@email.com', 'demo', 1, 92, 18000, 2000, 0, 50000, DATEADD(MONTH, -4, GETUTCDATE()));
INSERT INTO Members (Id, FullName, Phone, Email, PasswordHash, IsVerified, ReliabilityScore, TotalPaid, TotalPending, TotalLate, SavingsGoal, CreatedAt)
VALUES ('m2', 'Juan Dela Cruz', '09191234567', 'juan@email.com', 'demo', 1, 85, 15000, 3000, 1000, 30000, DATEADD(MONTH, -3, GETUTCDATE()));
INSERT INTO Members (Id, FullName, Phone, Email, PasswordHash, IsVerified, ReliabilityScore, TotalPaid, TotalPending, TotalLate, SavingsGoal, CreatedAt)
VALUES ('m3', 'Maria Santos', '09201234567', 'maria@email.com', 'demo', 1, 78, 12000, 4000, 2000, 25000, DATEADD(MONTH, -5, GETUTCDATE()));
INSERT INTO Members (Id, FullName, Phone, Email, PasswordHash, IsVerified, ReliabilityScore, TotalPaid, TotalPending, TotalLate, SavingsGoal, CreatedAt)
VALUES ('m4', 'Pedro Gonzales', '09211234567', 'pedro@email.com', 'demo', 1, 95, 20000, 1000, 0, 60000, DATEADD(MONTH, -2, GETUTCDATE()));

-- Cycles
INSERT INTO Cycles (Id, Name, HandlerId, HandlerName, ContributionAmount, TotalRounds, CurrentRound, Status, StartDate, MemberCount, TotalFund, Frequency, PayoutMethod, PayoutConfigured)
VALUES ('c1', 'Barangay Paluwagan', 'h1', 'Marco Villanueva', 2000, 10, 4, 'active', DATEADD(MONTH, -3, GETUTCDATE()), 9, 18000, 'weekly', 'spin the wheel', 1);
INSERT INTO Cycles (Id, Name, HandlerId, HandlerName, ContributionAmount, TotalRounds, CurrentRound, Status, StartDate, MemberCount, TotalFund, Frequency, PayoutMethod, PayoutConfigured)
VALUES ('c2', 'Market Vendors', 'h1', 'Marco Villanueva', 5000, 8, 2, 'active', DATEADD(MONTH, -1, GETUTCDATE()), 6, 30000, 'biweekly', 'spin the wheel', 1);
INSERT INTO Cycles (Id, Name, HandlerId, HandlerName, ContributionAmount, TotalRounds, CurrentRound, Status, StartDate, EndDate, MemberCount, TotalFund, Frequency, PayoutMethod, PayoutConfigured)
VALUES ('c3', 'Office Friends', 'h1', 'Marco Villanueva', 1500, 12, 12, 'completed', DATEADD(MONTH, -6, GETUTCDATE()), DATEADD(DAY, -7, GETUTCDATE()), 5, 7500, 'monthly', 'manual', 1);

-- Subscription Plans
INSERT INTO SubscriptionPlans (Id, Name, Price, Billing, Description, Color, IsPopular)
VALUES ('plan_basic', 'Basic', 0, 'free', 'Essential tools to get started with paluwagan', 'var(--slate)', 0);
INSERT INTO SubscriptionPlans (Id, Name, Price, Billing, Description, Color, IsPopular)
VALUES ('plan_premium', 'Premium', 299, 'monthly', 'Advanced features for growing handlers', 'var(--teal-current)', 1);
INSERT INTO SubscriptionPlans (Id, Name, Price, Billing, Description, Color, IsPopular)
VALUES ('plan_enterprise', 'Enterprise', 799, 'monthly', 'Full platform power for professional handlers', 'var(--coral-ember)', 0);

-- Plan Features
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_basic', 'Create up to 3 cycles');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_basic', 'Up to 10 members per cycle');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_basic', 'Basic payout scheduling');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_basic', 'Email support');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_premium', 'Unlimited cycles');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_premium', 'Up to 30 members per cycle');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_premium', 'Performance analytics');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_premium', 'Priority support');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_enterprise', 'Unlimited members per cycle');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_enterprise', 'AI scoring & insights');
INSERT INTO SubscriptionPlanFeatures (PlanId, Feature) VALUES ('plan_enterprise', 'Dedicated account manager');

-- User Subscriptions
INSERT INTO UserSubscriptions (Id, UserId, UserName, UserEmail, UserType, PlanId, PlanName, Status, StartDate, Price, Billing, PaymentMethod)
VALUES ('sub1', 'h1', 'Marco Villanueva', 'marco@pondocycle.com', 'handler', 'plan_premium', 'Premium', 'active', DATEADD(MONTH, -4, GETUTCDATE()), 299, 'monthly', 'GCash');
INSERT INTO UserSubscriptions (Id, UserId, UserName, UserEmail, UserType, PlanId, PlanName, Status, StartDate, Price, Billing, PaymentMethod)
VALUES ('sub2', 'h2', 'Alexandra Marie', 'alexandra@gmail.com', 'handler', 'plan_premium', 'Premium', 'active', DATEADD(MONTH, -2, GETUTCDATE()), 299, 'monthly', 'Maya');
INSERT INTO UserSubscriptions (Id, UserId, UserName, UserEmail, UserType, PlanId, PlanName, Status, StartDate, Price, Billing)
VALUES ('sub3', 'm1', 'Sofia Bautista', 'sofia@email.com', 'member', 'plan_basic', 'Basic', 'active', DATEADD(MONTH, -4, GETUTCDATE()), 0, 'free');
