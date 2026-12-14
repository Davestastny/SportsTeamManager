using UTB.SportTeam.Application.ViewModels;
using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.Abstraction
{
    public interface ITeamService
    {
        IList<Team> GetAll();
        Team? GetById(int id);
        void Create(Team team);
        void Edit(Team team);
        bool Delete(int id);
        TeamDetailViewModel? GetDetail(int id);
    }
}
