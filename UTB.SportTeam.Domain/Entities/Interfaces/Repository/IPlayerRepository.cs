using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Domain.Entities.Interfaces.Repository
{
    public interface IPlayerRepository : IRepository<Player, int>
    {
        IList<Player> GetAllWithTeam();
        Player? GetWithTeam(int id);
    }
}
