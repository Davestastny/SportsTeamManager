using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;

namespace UTB.SportTeam.Application.Implementation
{
    public class MatchService : IMatchService
    {
        private readonly IMatchRepository matchRepository;

        public MatchService(IMatchRepository matchRepository)
        {
            this.matchRepository = matchRepository;
        }

        public IList<Match> GetAll()
        {
            return matchRepository.GetAllWithTeam();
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
    }
}
