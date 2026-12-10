using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.Abstraction
{
    public interface IPlayerService
    {
        IList<Player> GetAll();
        Player? GetById(int id);
        void Create(Player player);
        void Edit(Player player);
        bool Delete(int id);
    }
}
