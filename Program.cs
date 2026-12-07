using Microsoft.EntityFrameworkCore;
using SkillManager.Components;
using SkillManager.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Register DbContextFactory for Blazor Server safety
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlite("Data Source=skills.db"));

var app = builder.Build();

// Ensure database is created on startup (for quick testing)
using (var scope = app.Services.CreateScope())
{
    var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<AppDbContext>>();
    using var db = factory.CreateDbContext();
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseAntiforgery();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
