using System.ComponentModel.DataAnnotations;

namespace UTB.SportTeam.Domain.Entities
{
    /// <summary>Herní post hráče (ukládá se do DB jako int).</summary>
    public enum PlayerPosition
    {
        [Display(Name = "Brankář")]
        Goalkeeper = 1,
        [Display(Name = "Obránce")]
        Defender = 2,
        [Display(Name = "Záložník")]
        Midfielder = 3,
        [Display(Name = "Útočník")]
        Forward = 4
    }

    /// <summary>Stav účasti hráče na tréninku (ukládá se do DB jako int).</summary>
    public enum AttendanceStatus
    {
        [Display(Name = "Přítomen")]
        Present = 1,
        [Display(Name = "Nepřítomen")]
        Absent = 2,
        [Display(Name = "Omluven")]
        Excused = 3,
        [Display(Name = "Zraněn")]
        Injured = 4
    }
}
