using UTB.SportTeam.Application.ViewModels;

namespace UTB.SportTeam.Application.Abstraction
{
    public interface IDashboardService
    {
        // teamId = null -> prehled za vsechny tymy
        DashboardViewModel GetDashboard(int? teamId);
    }
}
