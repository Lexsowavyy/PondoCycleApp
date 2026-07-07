using Microsoft.EntityFrameworkCore;
using MudBlazor;
using MudBlazor.Services;
using PondoCycle.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

builder.Services.Configure<Microsoft.AspNetCore.Components.Server.CircuitOptions>(options => options.DetailedErrors = true);

builder.Services.AddMudServices(config =>
{
    config.SnackbarConfiguration.PositionClass = Defaults.Classes.Position.BottomCenter;
    config.SnackbarConfiguration.PreventDuplicates = true;
    config.SnackbarConfiguration.NewestOnTop = true;
    config.SnackbarConfiguration.ShowCloseIcon = true;
    config.SnackbarConfiguration.VisibleStateDuration = 3000;
    config.SnackbarConfiguration.HideTransitionDuration = 200;
    config.SnackbarConfiguration.ShowTransitionDuration = 200;
});

builder.Services.AddDbContext<PondoCycleDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddSingleton<MockDataService>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<JoinRequestService>();
builder.Services.AddScoped<NotificationService>();
builder.Services.AddScoped<RiskAnalysisService>();
builder.Services.AddScoped<WellnessService>();
builder.Services.AddScoped<NudgeService>();

var app = builder.Build();

try
{
    using (var scope = app.Services.CreateScope())
    {
        var db = scope.ServiceProvider.GetRequiredService<PondoCycleDbContext>();
        db.Database.EnsureCreated();
    }
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Database init failed: {ex.Message}");
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}

app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<PondoCycle.Web.Components.App>()
    .AddInteractiveServerRenderMode();

app.Run();
