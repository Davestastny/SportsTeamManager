using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;

namespace UTB.SportTeam.Application.Implementation
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository playerRepository;

        public PlayerService(IPlayerRepository playerRepository)
        {
            this.playerRepository = playerRepository;
        }

        public IList<Player> GetAll()
        {
            return playerRepository.GetAllWithTeam();
        }

        public Player? GetById(int id)
        {
            return playerRepository.GetById(id);
        }

        public IList<Player> GetByTeam(int teamId)
        {
            return playerRepository.GetAll(p => p.TeamId == teamId)
                                   .OrderBy(p => p.JerseyNumber)
                                   .ToList();
        }

        public void Create(Player player)
        {
            playerRepository.Add(player);
        }

        public void Edit(Player player)
        {
            playerRepository.Edit(player);
        }

        public bool Delete(int id)
        {
            Player? player = playerRepository.GetById(id);
            if (player == null)
            {
                return false;
            }

            playerRepository.Delete(player);
            return true;
        }

        public bool IsJerseyNumberTaken(Player player)
        {
            // hledame jineho hrace (jine Id) ve stejnem tymu se stejnym cislem
            return playerRepository.GetAll(p => p.TeamId == player.TeamId
                                             && p.JerseyNumber == player.JerseyNumber
                                             && p.Id != player.Id).Any();
        }
    }
}
