using PondoCycle.Services.Models;

namespace PondoCycle.Services;

public class NotificationService
{
    private List<PaymentNotification> _payments = new();
    private List<PaymentReminder> _reminders = new();

    public event Action? OnChange;

    public IReadOnlyList<PaymentNotification> GetAllPayments() => _payments;
    public int GetProcessingCount() => _payments.Count(p => p.Status == PaymentStatus.Processing);

    public PaymentNotification SubmitPayment(string paymentId, string memberName,
        string groupName, string handlerName, decimal amount, PaymentMethod method)
    {
        var notif = new PaymentNotification
        {
            Id = $"pn_{DateTime.Now.Ticks}",
            PaymentId = paymentId,
            MemberName = memberName,
            GroupName = groupName,
            HandlerName = handlerName,
            Amount = amount,
            Method = method,
            PaidAt = DateTime.Now,
            Status = PaymentStatus.Processing
        };
        _payments.Insert(0, notif);
        OnChange?.Invoke();
        return notif;
    }

    public void ConfirmPayment(string id)
    {
        var p = _payments.FirstOrDefault(x => x.Id == id);
        if (p != null) { p.Status = PaymentStatus.Confirmed; OnChange?.Invoke(); }
    }

    public bool HasPaymentForId(string paymentId)
        => _payments.Any(p => p.PaymentId == paymentId);

    public PaymentNotification? GetPaymentForId(string paymentId)
        => _payments.FirstOrDefault(p => p.PaymentId == paymentId);

    public void SendReminder(PaymentReminder reminder)
    {
        _reminders.RemoveAll(r => r.PaymentId == reminder.PaymentId);
        _reminders.Insert(0, reminder);
        OnChange?.Invoke();
    }

    public IReadOnlyList<PaymentReminder> GetAllReminders() => _reminders;
}
