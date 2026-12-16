using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Constants;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Web.Models.ViewModel;

namespace UTB.SportTeam.Web.Controllers
{
    public class HomeController : Controller
    {
        private readonly IDashboardService dashboardService;
        private readonly IUserService userService;
        private readonly IPlayerService playerService;

        public HomeController(IDashboardService dashboardService, IUserService userService, IPlayerService playerService)
        {
            this.dashboardService = dashboardService;
            this.userService = userService;
            this.playerService = playerService;
        }

        public async Task<IActionResult> Index()
        {
            // neprihlaseny uzivatel vidi uvodni stranku, prihlaseny prehled (dashboard)
            if (User.Identity == null || !User.Identity.IsAuthenticated)
            {
                return View();
            }

            int? teamId = null;
            if (User.IsInRole(RoleNames.Hrac))
            {
                // hrac vidi jen svuj tym (pokud je ucet propojeny s hracem)
                int? playerId = await userService.GetPlayerIdAsync(User.Identity.Name!);
                Player? player = playerId == null ? null : playerService.GetById(playerId.Value);
                teamId = player?.TeamId;
            }

            return View("Dashboard", dashboardService.GetDashboard(teamId));
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
