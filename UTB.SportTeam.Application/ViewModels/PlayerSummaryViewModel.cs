namespace UTB.SportTeam.Application.ViewModels
{
    /// <summary>
    /// Souhrnne statistiky jednoho hrace (radek v prehledu tymu).
    /// </summary>
    public class PlayerSummaryViewModel
    {
        public int PlayerId { get; set; }
        public string FullName { get; set; } = string.Empty;
        public int JerseyNumber { get; set; }
        public int MatchesPlayed { get; set; }
        public int Goals { get; set; }
        public int Assists { get; set; }

        // podil treninku, na kterych byl hrac pritomen (0-100 %), null = zadna dochazka
        public int? AttendancePercent { get; set; }
    }
}
