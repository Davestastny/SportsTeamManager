using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.Abstraction
{
    public interface IMatchService
    {
        IList<Match> GetAll();
        Match? GetById(int id);
        void Create(Match match);
        void Edit(Match match);
        bool Delete(int id);
    }
}
