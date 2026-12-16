using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;

namespace UTB.SportTeam.Application.Implementation
{
    public class DashboardService : IDashboardService
    {
        private readonly ITeamRepository teamRepository;
        private readonly IPlayerRepository playerRepository;
        private readonly ITrainingRepository trainingRepository;
        private readonly IMatchRepository matchRepository;
        private readonly IPlayerMatchStatRepository statRepository;

        public DashboardService(ITeamRepository teamRepository, IPlayerRepository playerRepository,
                                ITrainingRepository trainingRepository, IMatchRepository matchRepository,
                                IPlayerMatchStatRepository statRepository)
        {
            this.teamRepository = teamRepository;
            this.playerRepository = playerRepository;
            this.trainingRepository = trainingRepository;
            this.matchRepository = matchRepository;
            this.statRepository = statRepository;
        }

        public DashboardViewModel GetDashboard(int? teamId)
        {
            DateTime now = DateTime.Now;

            // treninky a zapasy - pripadne jen pro jeden tym
            List<Training> trainings = trainingRepository.GetAllWithTeam()
                                                         .Where(t => teamId == null || t.TeamId == teamId)
                                                         .ToList();
            List<Match> matches = matchRepository.GetAllWithTeam()
                                                 .Where(m => teamId == null || m.TeamId == teamId)
                                                 .ToList();
            List<PlayerMatchStat> stats = statRepository.GetAllWithPlayer()
                                                        .Where(s => teamId == null || s.Player!.TeamId == teamId)
                                                        .ToList();

            DashboardViewModel dashboard = new DashboardViewModel
            {
                TeamName = teamId == null ? null : teamRepository.GetById(teamId.Value)?.Name,
                NextTrainings = trainings.Where(t => t.StartTime >= now).OrderBy(t => t.StartTime).Take(3).ToList(),
                NextMatches = matches.Where(m => !m.IsPlayed).OrderBy(m => m.MatchDate).Take(3).ToList(),
                LastResults = matches.Where(m => m.IsPlayed).OrderByDescending(m => m.MatchDate).Take(3).ToList(),
                TeamCount = teamRepository.GetAll().Count(),
                PlayerCount = playerRepository.GetAll(p => p.IsActive).Count(),
                TrainingCount = trainings.Count,
                MatchCount = matches.Count
            };

            // nejlepsi strelci - statistiky seskupime podle hrace
            dashboard.TopScorers = stats.GroupBy(s => s.Player!)
                                        .Select(g => new PlayerSummaryViewModel
                                        {
                                            PlayerId = g.Key.Id,
                                            FullName = g.Key.FullName,
                                            JerseyNumber = g.Key.JerseyNumber,
                                            MatchesPlayed = g.Count(),
                                            Goals = g.Sum(s => s.Goals),
                                            Assists = g.Sum(s => s.Assists)
                                        })
                                        .Where(p => p.Goals > 0)
                                        .OrderByDescending(p => p.Goals)
                                        .ThenByDescending(p => p.Assists)
                                        .Take(5)
                                        .ToList();

            return dashboard;
        }
    }
}
