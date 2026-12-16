using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;

namespace UTB.SportTeam.Application.Implementation
{
    public class PlayerService : IPlayerService
    {
        private readonly IPlayerRepository playerRepository;
        private readonly ITrainingAttendanceRepository attendanceRepository;
        private readonly IPlayerMatchStatRepository statRepository;

        public PlayerService(IPlayerRepository playerRepository,
                             ITrainingAttendanceRepository attendanceRepository,
                             IPlayerMatchStatRepository statRepository)
        {
            this.playerRepository = playerRepository;
            this.attendanceRepository = attendanceRepository;
            this.statRepository = statRepository;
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

        public PlayerStatsViewModel? GetStats(int playerId)
        {
            Player? player = playerRepository.GetWithTeam(playerId);
            if (player == null)
            {
                return null;
            }

            return new PlayerStatsViewModel
            {
                Player = player,
                Attendances = attendanceRepository.GetForPlayer(playerId),
                MatchStats = statRepository.GetForPlayer(playerId)
            };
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
