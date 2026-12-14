using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;

namespace UTB.SportTeam.Web.Controllers
{
    /// <summary>
    /// Klientska cast - prehled tymu, soupiska, plan treninku a zapasu, statistiky.
    /// Vidi ji kazdy prihlaseny uzivatel.
    /// </summary>
    [Authorize]
    public class TeamsController : Controller
    {
        private readonly ITeamService teamService;

        public TeamsController(ITeamService teamService)
        {
            this.teamService = teamService;
        }

        public IActionResult Index()
        {
            return View(teamService.GetAll());
        }

        public IActionResult Detail(int id)
        {
            TeamDetailViewModel? detail = teamService.GetDetail(id);
            if (detail == null)
            {
                return NotFound();
            }
            return View(detail);
        }
    }
}
