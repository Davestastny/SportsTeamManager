using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Web.Controllers
{
    /// <summary>
    /// Rozpis zapasu a vysledky pro prihlasene uzivatele, s filtrem podle tymu.
    /// </summary>
    [Authorize]
    public class MatchesController : Controller
    {
        private readonly IMatchService matchService;
        private readonly ITeamService teamService;

        public MatchesController(IMatchService matchService, ITeamService teamService)
        {
            this.matchService = matchService;
            this.teamService = teamService;
        }

        public IActionResult Index(int? teamId)
        {
            ViewBag.Teams = new SelectList(teamService.GetAll(), nameof(Team.Id), nameof(Team.Name), teamId);
            return View(matchService.GetForTeam(teamId));
        }

        public IActionResult Detail(int id)
        {
            Match? match = matchService.GetWithTeam(id);
            if (match == null)
            {
                return NotFound();
            }

            ViewBag.Stats = matchService.GetStats(id);
            return View(match);
        }
    }
}
