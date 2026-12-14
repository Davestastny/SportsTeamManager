using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;
using UTB.SportTeam.Domain.Constants;

namespace UTB.SportTeam.Web.Controllers
{
    /// <summary>
    /// Hrac vidi jen sve vlastni statistiky (podle propojeni uctu s hracem).
    /// </summary>
    [Authorize(Roles = RoleNames.Hrac)]
    public class MyStatsController : Controller
    {
        private readonly IUserService userService;
        private readonly IPlayerService playerService;

        public MyStatsController(IUserService userService, IPlayerService playerService)
        {
            this.userService = userService;
            this.playerService = playerService;
        }

        public async Task<IActionResult> Index()
        {
            int? playerId = await userService.GetPlayerIdAsync(User.Identity!.Name!);
            if (playerId == null)
            {
                // ucet zatim neni propojen s hracem
                return View("NotLinked");
            }

            PlayerStatsViewModel? stats = playerService.GetStats(playerId.Value);
            if (stats == null)
            {
                return View("NotLinked");
            }
            return View(stats);
        }
    }
}
