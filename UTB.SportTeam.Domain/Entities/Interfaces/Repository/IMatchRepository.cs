using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Domain.Entities.Interfaces.Repository
{
    public interface IMatchRepository : IRepository<Match, int>
    {
        IList<Match> GetAllWithTeam();
        Match? GetWithTeam(int id);
    }
}
