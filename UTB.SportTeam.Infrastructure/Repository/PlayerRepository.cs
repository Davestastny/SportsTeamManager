using Microsoft.EntityFrameworkCore;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;
using UTB.SportTeam.Infrastructure.Database;

namespace UTB.SportTeam.Infrastructure.Repository
{
    public class PlayerRepository : Repository<Player, int>, IPlayerRepository
    {
        public PlayerRepository(SportTeamDbContext context) : base(context)
        {
        }

        public IList<Player> GetAllWithTeam()
        {
            return dbSet.Include(p => p.Team)
                        .OrderBy(p => p.TeamId)
                        .ThenBy(p => p.JerseyNumber)
                        .ToList();
        }

        public Player? GetWithTeam(int id)
        {
            return dbSet.Include(p => p.Team)
                        .FirstOrDefault(p => p.Id == id);
        }
    }
}
