using Microsoft.AspNetCore.Identity;
using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Infrastructure.Identity
{
    /// <summary>
    /// Uzivatel aplikace (Identity). Uzivatel s roli Hrac muze byt propojen s hracem v DB.
    /// </summary>
    public class User : IdentityUser<int>
    {
        public int? PlayerId { get; set; }
        public Player? Player { get; set; }
    }
}
