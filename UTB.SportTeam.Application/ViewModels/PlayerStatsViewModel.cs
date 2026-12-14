using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.ViewModels
{
    /// <summary>
    /// Osobni statistiky hrace - dochazka na treninky a statistiky ze zapasu.
    /// </summary>
    public class PlayerStatsViewModel
    {
        public Player Player { get; set; } = null!;
        public IList<TrainingAttendance> Attendances { get; set; } = new List<TrainingAttendance>();
        public IList<PlayerMatchStat> MatchStats { get; set; } = new List<PlayerMatchStat>();

        public int TotalGoals => MatchStats.Sum(s => s.Goals);
        public int TotalAssists => MatchStats.Sum(s => s.Assists);
        public int TotalMinutes => MatchStats.Sum(s => s.MinutesPlayed);
        public int PresentCount => Attendances.Count(a => a.Status == AttendanceStatus.Present);
    }
}
