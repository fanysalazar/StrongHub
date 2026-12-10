using Microsoft.EntityFrameworkCore;
using StrongHub.Controllers;
using StrongHub.Data;
using StrongHub.Models;
using StrongHub.Web.Components;

// Entry point of the web application (Blazor Server).
WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents().AddInteractiveServerComponents();

// Database: SQLite file "stronghub.db". The factory creates a context for each operation.
builder.Services.AddDbContextFactory<StrongHubContext>(options => options.UseSqlite("Data Source=stronghub.db"));

// Repositories: one generic class for all tables, and a special one for routines (they have exercises).
builder.Services.AddSingleton(typeof(IRepository<>), typeof(EfRepository<>));
builder.Services.AddSingleton<IRepository<Routine>, RoutineRepository>();

// Controllers. "Scoped" means one copy for each browser connection, so each user has their own Session.
builder.Services.AddScoped<Session>();
builder.Services.AddScoped<AuthController>();
builder.Services.AddScoped<RegisterController>();
builder.Services.AddScoped<TrainerController>();
builder.Services.AddScoped<NotificationController>();
builder.Services.AddScoped<RoutineController>();
builder.Services.AddScoped<VisitController>();
builder.Services.AddScoped<BadgeController>();
builder.Services.AddScoped<HistoryController>();
builder.Services.AddScoped<StatisticsController>();
builder.Services.AddScoped<PaymentController>();
builder.Services.AddScoped<UserAdminController>();

WebApplication app = builder.Build();

// Create the database and import the test data the first time.
using (IServiceScope scope = app.Services.CreateScope())
{
    IDbContextFactory<StrongHubContext> factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<StrongHubContext>>();
    DatabaseSeeder.Seed(factory, Path.Combine(AppContext.BaseDirectory, "data"));
}

app.UseStaticFiles();
app.UseAntiforgery();
app.MapRazorComponents<App>().AddInteractiveServerRenderMode();
await app.RunAsync();
