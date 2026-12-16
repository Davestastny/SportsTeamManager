using System.Globalization;
using Microsoft.EntityFrameworkCore;
using Serilog;
using Serilog.Events;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.Implementation;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;
using UTB.SportTeam.Infrastructure.Database;
using UTB.SportTeam.Infrastructure.Identity;
using UTB.SportTeam.Infrastructure.Repository;
using UTB.SportTeam.Infrastructure.Services;

var builder = WebApplication.CreateBuilder(args);

// Ceska kultura (datumy), ale desetinna tecka - aby fungovaly inputy typu number i klientska validace
CultureInfo culture = new CultureInfo("cs-CZ");
culture.NumberFormat.NumberDecimalSeparator = ".";
CultureInfo.DefaultThreadCurrentCulture = culture;
CultureInfo.DefaultThreadCurrentUICulture = culture;

// Logovani pres Serilog - do konzole a do souboru Logs/log-YYYYMMDD.txt (novy soubor kazdy den)
builder.Services.AddSerilog(loggerConfiguration => loggerConfiguration
    .MinimumLevel.Information()
    .MinimumLevel.Override("Microsoft", LogEventLevel.Warning)
    .WriteTo.Console()
    .WriteTo.File("Logs/log-.txt", rollingInterval: RollingInterval.Day));

// Add services to the container.
builder.Services.AddControllersWithViews();

// Databáze - EF Core + MySQL (connection string je v appsettings.json)
string connectionString = builder.Configuration.GetConnectionString("MySql")!;
ServerVersion serverVersion;
try
{
    serverVersion = MySqlServerVersion.AutoDetect(connectionString);
}
catch
{
    // AutoDetect() hodi vyjimku, kdyz se neumi pripojit (napr. pri tvorbe migrace) - verze se zada rucne
    serverVersion = new MySqlServerVersion("8.0.43");
}
builder.Services.AddDbContext<SportTeamDbContext>(optionsBuilder => optionsBuilder.UseMySql(connectionString, serverVersion));

// Identity - prihlasovani uzivatelu a role (konfigurace, proto je zde Infrastructure povolena)
builder.Services.AddIdentity<User, Role>(options =>
    {
        options.User.RequireUniqueEmail = true;

        // jmeno muze obsahovat i ceskou diakritiku a mezeru (napr. "Pavel Jurák")
        options.User.AllowedUserNameCharacters =
            "abcdefghijklmnopqrstuvwxyzABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789-._@+ " +
            "áčďéěíňóřšťúůýžÁČĎÉĚÍŇÓŘŠŤÚŮÝŽ";

        // heslo staci z malych a velkych pismen a cisla, specialni znak neni povinny
        options.Password.RequireNonAlphanumeric = false;
    })
    .AddEntityFrameworkStores<SportTeamDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Account/Login";
    options.LogoutPath = "/Account/Logout";
    options.AccessDeniedPath = "/Account/AccessDenied";
});

// Registrace repozitářů
builder.Services.AddScoped<ITeamRepository, TeamRepository>();
builder.Services.AddScoped<IPlayerRepository, PlayerRepository>();
builder.Services.AddScoped<ITrainingRepository, TrainingRepository>();
builder.Services.AddScoped<IMatchRepository, MatchRepository>();
builder.Services.AddScoped<ITrainingAttendanceRepository, TrainingAttendanceRepository>();
builder.Services.AddScoped<IPlayerMatchStatRepository, PlayerMatchStatRepository>();

// Registrace aplikacnich sluzeb (controllery pracuji jen se sluzbami)
builder.Services.AddScoped<ITeamService, TeamService>();
builder.Services.AddScoped<IPlayerService, PlayerService>();
builder.Services.AddScoped<ITrainingService, TrainingService>();
builder.Services.AddScoped<IMatchService, MatchService>();
builder.Services.AddScoped<IAccountService, AccountIdentityService>();
builder.Services.AddScoped<IUserService, UserIdentityService>();
builder.Services.AddScoped<IFileUploadService, FileUploadService>();
builder.Services.AddScoped<IDashboardService, DashboardService>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();

app.UseRouting();

app.UseAuthentication();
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
