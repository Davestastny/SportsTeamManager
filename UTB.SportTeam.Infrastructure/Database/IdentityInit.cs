using Microsoft.AspNetCore.Identity;
using UTB.SportTeam.Domain.Constants;
using UTB.SportTeam.Infrastructure.Identity;

namespace UTB.SportTeam.Infrastructure.Database
{
    /// <summary>
    /// Seed roli a vychozich uzivatelu (HasData).
    /// Hashe hesel jsou predem vygenerovane, aby se migrace pri kazdem buildu nemenila.
    /// Hesla: admin = Admin123!, trener = Trener123!, hrac = Hrac123!
    /// </summary>
    internal class IdentityInit
    {
        public List<Role> CreateRoles()
        {
            return new List<Role>
            {
                new Role { Id = 1, Name = RoleNames.Admin, NormalizedName = "ADMIN", ConcurrencyStamp = "9cf14c2c-19e7-40d6-b744-8917505c3106" },
                new Role { Id = 2, Name = RoleNames.Trener, NormalizedName = "TRENER", ConcurrencyStamp = "be0efcde-9d0a-461d-8eb6-444b043d6660" },
                new Role { Id = 3, Name = RoleNames.Hrac, NormalizedName = "HRAC", ConcurrencyStamp = "29dafca7-cd20-4cd9-a3dd-4779d7bac3ee" }
            };
        }

        public List<User> CreateUsers()
        {
            return new List<User>
            {
                new User
                {
                    Id = 1,
                    UserName = "admin",
                    NormalizedUserName = "ADMIN",
                    Email = "admin@sportteam.cz",
                    NormalizedEmail = "ADMIN@SPORTTEAM.CZ",
                    EmailConfirmed = true,
                    PasswordHash = "AQAAAAIAAYagAAAAECB4rcIUnFiWx1xTkaWq05Gjaffh7df8E2J37xEPCNzCFuEN0v0TMsvvdH1bVnXuag==",
                    SecurityStamp = "SEJEZNAAFMXTQGMYUXWAKFQMBPOGFUQY",
                    ConcurrencyStamp = "b09a83ae-cfd3-4ee7-97e6-fbcf0b0fe78c"
                },
                new User
                {
                    Id = 2,
                    UserName = "trener",
                    NormalizedUserName = "TRENER",
                    Email = "trener@sportteam.cz",
                    NormalizedEmail = "TRENER@SPORTTEAM.CZ",
                    EmailConfirmed = true,
                    PasswordHash = "AQAAAAIAAYagAAAAEJ2CGRlwZh6TxxfzKUzjkhUM2lQXaun+Oz+iaStPN5+M2PEShWpEnekhDFozhgVIkg==",
                    SecurityStamp = "MAJXOSATJKOEM4YFF32Y5G2XPR5OFEL6",
                    ConcurrencyStamp = "7a8b315c-2d3f-4b7e-9a51-2e9c0f1d6a44"
                },
                new User
                {
                    Id = 3,
                    UserName = "hrac",
                    NormalizedUserName = "HRAC",
                    Email = "hrac@sportteam.cz",
                    NormalizedEmail = "HRAC@SPORTTEAM.CZ",
                    EmailConfirmed = true,
                    PasswordHash = "AQAAAAIAAYagAAAAEMd+Lh/L00HgcY+gDZpLyrJYc9OmQm3Omj9w5oVxeudiK+4pzfo95efpmqUduwaBjA==",
                    SecurityStamp = "QHOW2KPCWEB4MEBKDMAXSXXHSXB4BXNN",
                    ConcurrencyStamp = "c2d4e6f8-1a3b-4c5d-8e7f-9a0b1c2d3e4f",
                    PlayerId = 4 // propojeno s hracem Martin Kucera
                }
            };
        }

        public List<IdentityUserRole<int>> CreateUserRoles()
        {
            return new List<IdentityUserRole<int>>
            {
                new IdentityUserRole<int> { UserId = 1, RoleId = 1 },
                new IdentityUserRole<int> { UserId = 2, RoleId = 2 },
                new IdentityUserRole<int> { UserId = 3, RoleId = 3 }
            };
        }
    }
}
