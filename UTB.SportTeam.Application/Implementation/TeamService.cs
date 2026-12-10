using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;

namespace UTB.SportTeam.Application.Implementation
{
    public class TeamService : ITeamService
    {
        private readonly ITeamRepository teamRepository;

        public TeamService(ITeamRepository teamRepository)
        {
            this.teamRepository = teamRepository;
        }

        public IList<Team> GetAll()
        {
            return teamRepository.GetAll().OrderBy(t => t.Name).ToList();
        }

        public Team? GetById(int id)
        {
            return teamRepository.GetById(id);
        }

        public void Create(Team team)
        {
            teamRepository.Add(team);
        }

        public void Edit(Team team)
        {
            teamRepository.Edit(team);
        }

        public bool Delete(int id)
        {
            Team? team = teamRepository.GetById(id);
            if (team == null)
            {
                return false;
            }

            teamRepository.Delete(team);
            return true;
        }
    }
}
