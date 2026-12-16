using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.Abstraction
{
    public interface IMatchService
    {
        IList<Match> GetAll();
        IList<Match> GetForTeam(int? teamId);
        Match? GetById(int id);
        void Create(Match match);
        void Edit(Match match);
        bool Delete(int id);
        Match? GetWithTeam(int id);

        // statistiky hracu v zapase
        IList<PlayerMatchStat> GetStats(int matchId);
        PlayerMatchStat? GetStat(int id);
        void AddStat(PlayerMatchStat stat);
        void EditStat(PlayerMatchStat stat);
        bool DeleteStat(int id);
        bool StatExists(PlayerMatchStat stat);
    }
}
