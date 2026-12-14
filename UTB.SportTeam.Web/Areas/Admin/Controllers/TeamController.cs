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
        private readonly ILogger<TeamController> logger;

        public TeamController(ITeamService teamService, ILogger<TeamController> logger)
        {
            this.teamService = teamService;
            this.logger = logger;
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
            logger.LogInformation("{User} vytvoril tym {TeamName} (Id {TeamId})", User.Identity?.Name, team.Name, team.Id);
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
            logger.LogInformation("{User} upravil tym Id {TeamId}", User.Identity?.Name, team.Id);
            TempData["Message"] = "Tým byl upraven.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!teamService.Delete(id))
            {
                logger.LogWarning("Pokus o smazani neexistujiciho tymu Id {TeamId}", id);
                return NotFound();
            }

            logger.LogInformation("{User} smazal tym Id {TeamId}", User.Identity?.Name, id);

            TempData["Message"] = "Tým byl smazán.";
            return RedirectToAction(nameof(Index));
        }
    }
}
