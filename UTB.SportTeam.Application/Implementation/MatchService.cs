using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;

namespace UTB.SportTeam.Application.Implementation
{
    public class MatchService : IMatchService
    {
        private readonly IMatchRepository matchRepository;
        private readonly IPlayerMatchStatRepository statRepository;

        public MatchService(IMatchRepository matchRepository, IPlayerMatchStatRepository statRepository)
        {
            this.matchRepository = matchRepository;
            this.statRepository = statRepository;
        }

        public IList<Match> GetAll()
        {
            return matchRepository.GetAllWithTeam();
        }

        public IList<Match> GetForTeam(int? teamId)
        {
            // teamId = null -> zapasy vsech tymu
            return matchRepository.GetAllWithTeam()
                                  .Where(m => teamId == null || m.TeamId == teamId)
                                  .ToList();
        }

        public Match? GetById(int id)
        {
            return matchRepository.GetById(id);
        }

        public void Create(Match match)
        {
            matchRepository.Add(match);
        }

        public void Edit(Match match)
        {
            matchRepository.Edit(match);
        }

        public bool Delete(int id)
        {
            Match? match = matchRepository.GetById(id);
            if (match == null)
            {
                return false;
            }

            matchRepository.Delete(match);
            return true;
        }

        public Match? GetWithTeam(int id)
        {
            return matchRepository.GetWithTeam(id);
        }

        public IList<PlayerMatchStat> GetStats(int matchId)
        {
            return statRepository.GetForMatch(matchId);
        }

        public PlayerMatchStat? GetStat(int id)
        {
            return statRepository.GetById(id);
        }

        public void AddStat(PlayerMatchStat stat)
        {
            statRepository.Add(stat);
        }

        public void EditStat(PlayerMatchStat stat)
        {
            statRepository.Edit(stat);
        }

        public bool DeleteStat(int id)
        {
            PlayerMatchStat? stat = statRepository.GetById(id);
            if (stat == null)
            {
                return false;
            }

            statRepository.Delete(stat);
            return true;
        }

        public bool StatExists(PlayerMatchStat stat)
        {
            // hrac uz ma v tomto zapase jiny radek statistik
            return statRepository.GetAll(s => s.MatchId == stat.MatchId
                                           && s.PlayerId == stat.PlayerId
                                           && s.Id != stat.Id).Any();
        }
    }
}
