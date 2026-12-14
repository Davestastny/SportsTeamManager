using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Constants;
using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Web.Areas.Admin.Controllers
{
    [Area("Admin")]
    [Authorize(Roles = RoleNames.AdminOrTrener)]
    public class MatchController : Controller
    {
        private readonly IMatchService matchService;
        private readonly ITeamService teamService;
        private readonly ILogger<MatchController> logger;

        public MatchController(IMatchService matchService, ITeamService teamService, ILogger<MatchController> logger)
        {
            this.matchService = matchService;
            this.teamService = teamService;
            this.logger = logger;
        }

        public IActionResult Index()
        {
            return View(matchService.GetAll());
        }

        // detail zapasu = statistiky hracu
        public IActionResult Details(int id)
        {
            Match? match = matchService.GetWithTeam(id);
            if (match == null)
            {
                return NotFound();
            }

            ViewBag.Stats = matchService.GetStats(id);
            return View(match);
        }

        [HttpGet]
        public IActionResult Create()
        {
            FillTeams();
            return View(new Match { MatchDate = DateTime.Today.AddDays(7).AddHours(15), IsHomeMatch = true });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Match match)
        {
            ValidateScore(match);
            if (!ModelState.IsValid)
            {
                FillTeams();
                return View(match);
            }

            matchService.Create(match);
            logger.LogInformation("{User} naplanoval zapas proti {Opponent} (Id {MatchId})", User.Identity?.Name, match.Opponent, match.Id);
            TempData["Message"] = "Zápas byl naplánován.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Match? match = matchService.GetById(id);
            if (match == null)
            {
                return NotFound();
            }

            FillTeams();
            return View(match);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Match match)
        {
            ValidateScore(match);
            if (!ModelState.IsValid)
            {
                FillTeams();
                return View(match);
            }

            matchService.Edit(match);
            logger.LogInformation("{User} upravil zapas Id {MatchId}, skore {GoalsFor}:{GoalsAgainst}", User.Identity?.Name, match.Id, match.GoalsFor, match.GoalsAgainst);
            TempData["Message"] = "Zápas byl upraven.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!matchService.Delete(id))
            {
                logger.LogWarning("Pokus o smazani neexistujiciho zapasu Id {MatchId}", id);
                return NotFound();
            }

            logger.LogInformation("{User} smazal zapas Id {MatchId}", User.Identity?.Name, id);

            TempData["Message"] = "Zápas byl smazán.";
            return RedirectToAction(nameof(Index));
        }

        // skore se zadava cele (obe cisla), nebo vubec (zapas jeste nebyl odehran)
        private void ValidateScore(Match match)
        {
            if (match.GoalsFor.HasValue != match.GoalsAgainst.HasValue)
            {
                ModelState.AddModelError(string.Empty, "Vyplňte obě čísla skóre, nebo nechte obě prázdná.");
            }
        }

        private void FillTeams()
        {
            ViewBag.Teams = new SelectList(teamService.GetAll(), nameof(Team.Id), nameof(Team.Name));
        }
    }
}
