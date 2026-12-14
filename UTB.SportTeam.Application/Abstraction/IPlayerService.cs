using UTB.SportTeam.Application.ViewModels;
using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.Abstraction
{
    public interface IPlayerService
    {
        IList<Player> GetAll();
        Player? GetById(int id);
        IList<Player> GetByTeam(int teamId);
        void Create(Player player);
        void Edit(Player player);
        bool Delete(int id);
        PlayerStatsViewModel? GetStats(int playerId);

        // serverova validace - cislo dresu musi byt v ramci tymu unikatni
        bool IsJerseyNumberTaken(Player player);
    }
}
