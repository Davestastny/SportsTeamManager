using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Domain.Entities.Interfaces.Repository
{
    public interface ITeamRepository : IRepository<Team, int>
    {
        // tym vcetne hracu (s dochazkou a statistikami), treninku a zapasu
        Team? GetWithDetails(int id);
    }
}
