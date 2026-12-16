using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;

namespace UTB.SportTeam.Web.Controllers
{
    /// <summary>
    /// Verejny profil hrace (pro prihlasene) - zakladni udaje a statistiky ze zapasu.
    /// Dochazku na treninky vidi jen hrac sam (Moje statistiky) a trener v administraci.
    /// </summary>
    [Authorize]
    public class PlayersController : Controller
    {
        private readonly IPlayerService playerService;

        public PlayersController(IPlayerService playerService)
        {
            this.playerService = playerService;
        }

        public IActionResult Detail(int id)
        {
            PlayerStatsViewModel? stats = playerService.GetStats(id);
            if (stats == null)
            {
                return NotFound();
            }
            return View(stats);
        }
    }
}
