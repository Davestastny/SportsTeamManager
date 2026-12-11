using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Constants;
using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Web.Areas.Admin.Controllers
{
    /// <summary>
    /// Zapis statistik hrace v konkretnim zapase.
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = RoleNames.AdminOrTrener)]
    public class MatchStatController : Controller
    {
        private readonly IMatchService matchService;
        private readonly IPlayerService playerService;

        public MatchStatController(IMatchService matchService, IPlayerService playerService)
        {
            this.matchService = matchService;
            this.playerService = playerService;
        }

        [HttpGet]
        public IActionResult Create(int matchId)
        {
            Match? match = matchService.GetById(matchId);
            if (match == null)
            {
                return NotFound();
            }

            FillPlayers(match.TeamId);
            return View(new PlayerMatchStat { MatchId = matchId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(PlayerMatchStat stat)
        {
            Validate(stat);
            if (!ModelState.IsValid)
            {
                FillPlayersForMatch(stat.MatchId);
                return View(stat);
            }

            matchService.AddStat(stat);
            TempData["Message"] = "Statistika byla zapsána.";
            return RedirectToAction("Details", "Match", new { id = stat.MatchId });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            PlayerMatchStat? stat = matchService.GetStat(id);
            if (stat == null)
            {
                return NotFound();
            }

            FillPlayersForMatch(stat.MatchId);
            return View(stat);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(PlayerMatchStat stat)
        {
            Validate(stat);
            if (!ModelState.IsValid)
            {
                FillPlayersForMatch(stat.MatchId);
                return View(stat);
            }

            matchService.EditStat(stat);
            TempData["Message"] = "Statistika byla upravena.";
            return RedirectToAction("Details", "Match", new { id = stat.MatchId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, int matchId)
        {
            if (!matchService.DeleteStat(id))
            {
                return NotFound();
            }

            TempData["Message"] = "Statistika byla smazána.";
            return RedirectToAction("Details", "Match", new { id = matchId });
        }

        private void Validate(PlayerMatchStat stat)
        {
            if (matchService.StatExists(stat))
            {
                ModelState.AddModelError(nameof(PlayerMatchStat.PlayerId), "Tento hráč už má v zápase zapsané statistiky.");
            }
        }

        private void FillPlayersForMatch(int matchId)
        {
            Match? match = matchService.GetById(matchId);
            FillPlayers(match?.TeamId ?? 0);
        }

        private void FillPlayers(int teamId)
        {
            ViewBag.Players = new SelectList(playerService.GetByTeam(teamId), nameof(Player.Id), nameof(Player.FullName));
        }
    }
}
