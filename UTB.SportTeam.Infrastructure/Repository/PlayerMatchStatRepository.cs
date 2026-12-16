using Microsoft.EntityFrameworkCore;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;
using UTB.SportTeam.Infrastructure.Database;

namespace UTB.SportTeam.Infrastructure.Repository
{
    public class PlayerMatchStatRepository : Repository<PlayerMatchStat, int>, IPlayerMatchStatRepository
    {
        public PlayerMatchStatRepository(SportTeamDbContext context) : base(context)
        {
        }

        public IList<PlayerMatchStat> GetForMatch(int matchId)
        {
            return dbSet.Include(s => s.Player)
                        .Where(s => s.MatchId == matchId)
                        .OrderBy(s => s.Player!.JerseyNumber)
                        .ToList();
        }

        public IList<PlayerMatchStat> GetAllWithPlayer()
        {
            return dbSet.Include(s => s.Player).ToList();
        }

        public IList<PlayerMatchStat> GetForPlayer(int playerId)
        {
            return dbSet.Include(s => s.Match)
                        .Where(s => s.PlayerId == playerId)
                        .OrderByDescending(s => s.Match!.MatchDate)
                        .ToList();
        }
    }
}
