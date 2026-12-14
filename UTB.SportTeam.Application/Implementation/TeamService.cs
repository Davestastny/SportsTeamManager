using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;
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

        public TeamDetailViewModel? GetDetail(int id)
        {
            Team? team = teamRepository.GetWithDetails(id);
            if (team == null)
            {
                return null;
            }

            DateTime now = DateTime.Now;
            List<Player> activePlayers = team.Players.Where(p => p.IsActive).OrderBy(p => p.JerseyNumber).ToList();

            TeamDetailViewModel detail = new TeamDetailViewModel
            {
                Team = team,
                Players = activePlayers,
                UpcomingTrainings = team.Trainings.Where(t => t.StartTime >= now).OrderBy(t => t.StartTime).ToList(),
                UpcomingMatches = team.Matches.Where(m => !m.IsPlayed).OrderBy(m => m.MatchDate).ToList(),
                PlayedMatches = team.Matches.Where(m => m.IsPlayed).OrderByDescending(m => m.MatchDate).ToList()
            };

            // statistiky hracu - serazene podle golu (nejlepsi strelci nahore)
            foreach (Player player in activePlayers)
            {
                int attendanceCount = player.TrainingAttendances.Count;
                int presentCount = player.TrainingAttendances.Count(a => a.Status == AttendanceStatus.Present);

                detail.PlayerStats.Add(new PlayerSummaryViewModel
                {
                    PlayerId = player.Id,
                    FullName = player.FullName,
                    JerseyNumber = player.JerseyNumber,
                    MatchesPlayed = player.MatchStats.Count,
                    Goals = player.MatchStats.Sum(s => s.Goals),
                    Assists = player.MatchStats.Sum(s => s.Assists),
                    AttendancePercent = attendanceCount == 0 ? null : presentCount * 100 / attendanceCount
                });
            }
            detail.PlayerStats = detail.PlayerStats.OrderByDescending(s => s.Goals).ThenByDescending(s => s.Assists).ToList();

            return detail;
        }
    }
}
