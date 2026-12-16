using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.ViewModels
{
    /// <summary>
    /// Nadchazejici trenink z pohledu hrace - vcetne jeho vlastni odpovedi (prijdu / omluven).
    /// </summary>
    public class MyTrainingViewModel
    {
        public Training Training { get; set; } = null!;

        // null = hrac zatim neodpovedel
        public AttendanceStatus? Status { get; set; }
        public string? Note { get; set; }
    }
}
