using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Domain.Entities.Interfaces.Repository
{
    public interface IPlayerMatchStatRepository : IRepository<PlayerMatchStat, int>
    {
        IList<PlayerMatchStat> GetForMatch(int matchId);
        IList<PlayerMatchStat> GetForPlayer(int playerId);
        IList<PlayerMatchStat> GetAllWithPlayer();
    }
}
