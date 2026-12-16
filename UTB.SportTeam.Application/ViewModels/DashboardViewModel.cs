using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.ViewModels
{
    /// <summary>
    /// Data pro uvodni prehled po prihlaseni.
    /// Hrac vidi jen svuj tym, admin a trener vsechny tymy.
    /// </summary>
    public class DashboardViewModel
    {
        // nazev tymu, pokud je prehled jen pro jeden tym (hrac)
        public string? TeamName { get; set; }

        public IList<Training> NextTrainings { get; set; } = new List<Training>();
        public IList<Match> NextMatches { get; set; } = new List<Match>();
        public IList<Match> LastResults { get; set; } = new List<Match>();
        public IList<PlayerSummaryViewModel> TopScorers { get; set; } = new List<PlayerSummaryViewModel>();

        // souhrnna cisla pro admina a trenera
        public int TeamCount { get; set; }
        public int PlayerCount { get; set; }
        public int TrainingCount { get; set; }
        public int MatchCount { get; set; }
    }
}
