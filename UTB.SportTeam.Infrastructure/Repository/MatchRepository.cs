using Microsoft.EntityFrameworkCore;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;
using UTB.SportTeam.Infrastructure.Database;

namespace UTB.SportTeam.Infrastructure.Repository
{
    public class MatchRepository : Repository<Match, int>, IMatchRepository
    {
        public MatchRepository(SportTeamDbContext context) : base(context)
        {
        }

        public IList<Match> GetAllWithTeam()
        {
            return dbSet.Include(m => m.Team)
                        .OrderByDescending(m => m.MatchDate)
                        .ToList();
        }

        public Match? GetWithTeam(int id)
        {
            return dbSet.Include(m => m.Team)
                        .FirstOrDefault(m => m.Id == id);
        }
    }
}
