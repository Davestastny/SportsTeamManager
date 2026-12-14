using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.ViewModels
{
    /// <summary>
    /// Detail tymu pro klientskou cast - soupiska, plan a statistiky.
    /// </summary>
    public class TeamDetailViewModel
    {
        public Team Team { get; set; } = null!;
        public IList<Player> Players { get; set; } = new List<Player>();
        public IList<Training> UpcomingTrainings { get; set; } = new List<Training>();
        public IList<Match> UpcomingMatches { get; set; } = new List<Match>();
        public IList<Match> PlayedMatches { get; set; } = new List<Match>();
        public IList<PlayerSummaryViewModel> PlayerStats { get; set; } = new List<PlayerSummaryViewModel>();

        public int Wins => PlayedMatches.Count(m => m.GoalsFor > m.GoalsAgainst);
        public int Draws => PlayedMatches.Count(m => m.GoalsFor == m.GoalsAgainst);
        public int Losses => PlayedMatches.Count(m => m.GoalsFor < m.GoalsAgainst);
    }
}
