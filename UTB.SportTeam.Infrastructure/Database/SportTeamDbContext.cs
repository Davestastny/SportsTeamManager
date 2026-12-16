using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Infrastructure.Identity;

namespace UTB.SportTeam.Infrastructure.Database
{
    /// <summary>
    /// Databázový kontext – v aplikaci reprezentuje databázi.
    /// Každý DbSet odpovídá jedné tabulce.
    /// Dedi z IdentityDbContext, takze obsahuje i tabulky pro uzivatele a role.
    /// </summary>
    public class SportTeamDbContext : IdentityDbContext<User, Role, int>
    {
        public DbSet<Team> Teams { get; set; } = null!;
        public DbSet<Player> Players { get; set; } = null!;
        public DbSet<Training> Trainings { get; set; } = null!;
        public DbSet<TrainingAttendance> TrainingAttendances { get; set; } = null!;
        public DbSet<Match> Matches { get; set; } = null!;
        public DbSet<PlayerMatchStat> PlayerMatchStats { get; set; } = null!;

        public SportTeamDbContext(DbContextOptions<SportTeamDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Načte všechny třídy implementující IEntityTypeConfiguration<T> ze složky Configurations
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(SportTeamDbContext).Assembly);

            // Seeding – počáteční data
            DatabaseInit databaseInit = new DatabaseInit();
            modelBuilder.Entity<Team>().HasData(databaseInit.CreateTeams());
            modelBuilder.Entity<Player>().HasData(databaseInit.CreatePlayers());
            modelBuilder.Entity<Training>().HasData(databaseInit.CreateTrainings());
            modelBuilder.Entity<TrainingAttendance>().HasData(databaseInit.CreateTrainingAttendances());
            modelBuilder.Entity<Match>().HasData(databaseInit.CreateMatches());
            modelBuilder.Entity<PlayerMatchStat>().HasData(databaseInit.CreatePlayerMatchStats());

            // dalsi ukazkova data (HasData lze volat opakovane - data se pridaji)
            modelBuilder.Entity<Team>().HasData(databaseInit.CreateMoreTeams());
            modelBuilder.Entity<Player>().HasData(databaseInit.CreateMorePlayers());
            modelBuilder.Entity<Training>().HasData(databaseInit.CreateMoreTrainings());
            modelBuilder.Entity<TrainingAttendance>().HasData(databaseInit.CreateMoreTrainingAttendances());
            modelBuilder.Entity<Match>().HasData(databaseInit.CreateMoreMatches());
            modelBuilder.Entity<PlayerMatchStat>().HasData(databaseInit.CreateMorePlayerMatchStats());

            // Seeding roli a uzivatelu
            IdentityInit identityInit = new IdentityInit();
            modelBuilder.Entity<Role>().HasData(identityInit.CreateRoles());
            modelBuilder.Entity<User>().HasData(identityInit.CreateUsers());
            modelBuilder.Entity<IdentityUserRole<int>>().HasData(identityInit.CreateUserRoles());
        }
    }
}
