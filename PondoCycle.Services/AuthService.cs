using Microsoft.EntityFrameworkCore;
using PondoCycle.Services.Models;

namespace PondoCycle.Services;

public class AuthService
{
    private readonly PondoCycleDbContext _db;
    private readonly MockDataService _data;

    public AuthService(PondoCycleDbContext db, MockDataService data)
    {
        _db = db;
        _data = data;
    }

    public bool IsHandlerAuthenticated { get; private set; }
    public bool IsMemberAuthenticated { get; private set; }
    public bool IsSuperAdminAuthenticated { get; private set; }
    public string CurrentHandlerId { get; private set; } = string.Empty;
    public string CurrentMemberId { get; private set; } = string.Empty;
    public string CurrentSuperAdminId { get; private set; } = string.Empty;

    public event Action? OnAuthChange;

    public SuperAdmin? AuthenticateSuperAdmin(string email, string password)
    {
        var sa = _data.SuperAdmins.FirstOrDefault(s => s.Email.Equals(email) && s.PasswordHash == password);
        if (sa != null)
        {
            IsSuperAdminAuthenticated = true;
            CurrentSuperAdminId = sa.Id;
            _data.CurrentSuperAdmin = sa;
            OnAuthChange?.Invoke();
        }
        return sa;
    }

    public void LogoutSuperAdmin()
    {
        IsSuperAdminAuthenticated = false;
        CurrentSuperAdminId = string.Empty;
        _data.CurrentSuperAdmin = null;
        OnAuthChange?.Invoke();
    }

    public async Task<Handler?> AuthenticateHandler(string email, string password)
    {
        Handler? handler = null;
        try { handler = await _db.Handlers.FirstOrDefaultAsync(h => h.Email.Equals(email) && h.PasswordHash == password); }
        catch { }
        handler ??= _data.Handlers.FirstOrDefault(h => h.Email.Equals(email) && h.PasswordHash == password);
        if (handler != null)
        {
            LoginHandler(handler.Id);
            _data.CurrentHandler = handler;
        }
        return handler;
    }

    public async Task<Member?> AuthenticateMember(string email, string password)
    {
        Member? member = null;
        try { member = await _db.Members.FirstOrDefaultAsync(m => m.Email.Equals(email) && m.PasswordHash == password); }
        catch { }
        member ??= _data.Members.FirstOrDefault(m => m.Email.Equals(email) && m.PasswordHash == password);
        if (member != null)
        {
            LoginMember(member.Id);
            _data.CurrentMember = member;
        }
        return member;
    }

    public async Task<Handler?> RegisterHandler(Handler handler)
    {
        if (_data.Handlers.Any(h => h.Email == handler.Email))
            return null;
        handler.Id = "h" + Guid.NewGuid().ToString("N")[..8];
        handler.IsVerified = true;
        handler.CreatedAt = DateTime.UtcNow;
        _data.Handlers.Add(handler);
        try { _db.Handlers.Add(handler); await _db.SaveChangesAsync(); } catch { }
        LoginHandler(handler.Id);
        _data.CurrentHandler = handler;
        return handler;
    }

    public async Task<Member?> RegisterMember(Member member)
    {
        if (_data.Members.Any(m => m.Email == member.Email))
            return null;
        member.Id = "m" + Guid.NewGuid().ToString("N")[..8];
        member.IsVerified = true;
        member.CreatedAt = DateTime.UtcNow;
        _data.Members.Add(member);
        try { _db.Members.Add(member); await _db.SaveChangesAsync(); } catch { }
        LoginMember(member.Id);
        _data.CurrentMember = member;
        return member;
    }

    public void LoginHandler(string handlerId)
    {
        IsHandlerAuthenticated = true;
        CurrentHandlerId = handlerId;
        OnAuthChange?.Invoke();
    }

    public void LoginMember(string memberId)
    {
        IsMemberAuthenticated = true;
        CurrentMemberId = memberId;
        OnAuthChange?.Invoke();
    }

    public void LogoutHandler()
    {
        IsHandlerAuthenticated = false;
        CurrentHandlerId = string.Empty;
        _data.CurrentHandler = null;
        OnAuthChange?.Invoke();
    }

    public void LogoutMember()
    {
        IsMemberAuthenticated = false;
        CurrentMemberId = string.Empty;
        _data.CurrentMember = null;
        OnAuthChange?.Invoke();
    }

    public bool IsAuthenticated => IsHandlerAuthenticated || IsMemberAuthenticated || IsSuperAdminAuthenticated;
}
