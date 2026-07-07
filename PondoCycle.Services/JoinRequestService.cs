using PondoCycle.Services.Models;

namespace PondoCycle.Services;

public class JoinRequestService
{
    private List<JoinRequest> _requests = new();

    public event Action? OnChange;

    public IReadOnlyList<JoinRequest> GetAll() => _requests;
    public IReadOnlyList<JoinRequest> GetPending() => _requests.Where(r => r.Status == "pending").ToList();
    public int PendingCount => _requests.Count(r => r.Status == "pending");

    public void Add(JoinRequest request)
    {
        _requests.Insert(0, request);
        OnChange?.Invoke();
    }

    public void Approve(string id)
    {
        var r = _requests.FirstOrDefault(x => x.Id == id);
        if (r != null) { r.Status = "approved"; OnChange?.Invoke(); }
    }

    public void Reject(string id)
    {
        var r = _requests.FirstOrDefault(x => x.Id == id);
        if (r != null) { r.Status = "rejected"; OnChange?.Invoke(); }
    }

    public void Seed(List<JoinRequest> requests)
    {
        _requests = requests;
    }
}
