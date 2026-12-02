using Microsoft.EntityFrameworkCore;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;
using UTB.SportTeam.Infrastructure.Database;
using UTB.SportTeam.Infrastructure.Repository;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllersWithViews();

// Databáze - EF Core + MySQL (connection string je v appsettings.json)
string connectionString = builder.Configuration.GetConnectionString("MySql")!;
ServerVersion serverVersion = MySqlServerVersion.AutoDetect(connectionString);
if (serverVersion == null)
{
    // pokud AutoDetect() nefunguje, je možné verzi zadat ručně
    serverVersion = new MySqlServerVersion("8.0.43");
}
builder.Services.AddDbContext<SportTeamDbContext>(optionsBuilder => optionsBuilder.UseMySql(connectionString, serverVersion));

// Registrace repozitářů
builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<ITrainingRepository, TrainingRepository>();
builder.Services.AddScoped<IMatchRepository, MatchRepository>();
builder.Services.AddScoped<ITrainingAttendanceRepository, TrainingAttendanceRepository>();
builder.Services.AddScoped<IPlayerMatchStatRepository, PlayerMatchStatRepository>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthorization();

app.MapStaticAssets();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}")
    .WithStaticAssets();

app.Run();
