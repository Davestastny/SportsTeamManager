using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Constants;
using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleNames.AdminOrTrener)]
    public class TeamController : Controller
    {
        private readonly ITeamService teamService;

        public TeamController(ITeamService teamService)
        {
            this.teamService = teamService;
        }

        public IActionResult Index()
        {
            return View(teamService.GetAll());
        }

        [HttpGet]
        public IActionResult Create()
        {
            return View(new Team());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Team team)
        {
            if (!ModelState.IsValid)
            {
                return View(team);
            }

            teamService.Create(team);
            TempData["Message"] = "Tým byl vytvořen.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Team? team = teamService.GetById(id);
            if (team == null)
            {
                return NotFound();
            }
            return View(team);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Team team)
        {
            if (!ModelState.IsValid)
            {
                return View(team);
            }

            teamService.Edit(team);
            TempData["Message"] = "Tým byl upraven.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!teamService.Delete(id))
            {
                return NotFound();
            }

            TempData["Message"] = "Tým byl smazán.";
            return RedirectToAction(nameof(Index));
        }
    }
}
