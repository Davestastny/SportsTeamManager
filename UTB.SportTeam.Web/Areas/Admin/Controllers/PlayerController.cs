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
    public class PlayerController : Controller
    {
        private readonly IPlayerService playerService;
        private readonly ITeamService teamService;

        public PlayerController(IPlayerService playerService, ITeamService teamService)
        {
            this.playerService = playerService;
            this.teamService = teamService;
        }

        public IActionResult Index()
        {
            return View(playerService.GetAll());
        }

        [HttpGet]
        public IActionResult Create()
        {
            FillTeams();
            return View(new Player { DateOfBirth = DateTime.Today.AddYears(-18) });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Player player)
        {
            ValidateJerseyNumber(player);
            if (!ModelState.IsValid)
            {
                FillTeams();
                return View(player);
            }

            playerService.Create(player);
            TempData["Message"] = "Hráč byl přidán.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Player? player = playerService.GetById(id);
            if (player == null)
            {
                return NotFound();
            }

            FillTeams();
            return View(player);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Player player)
        {
            ValidateJerseyNumber(player);
            if (!ModelState.IsValid)
            {
                FillTeams();
                return View(player);
            }

            playerService.Edit(player);
            TempData["Message"] = "Hráč byl upraven.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!playerService.Delete(id))
            {
                return NotFound();
            }

            TempData["Message"] = "Hráč byl smazán.";
            return RedirectToAction(nameof(Index));
        }

        // serverova validace, kterou nejde zapsat atributem (potrebuje data z DB)
        private void ValidateJerseyNumber(Player player)
        {
            if (playerService.IsJerseyNumberTaken(player))
            {
                ModelState.AddModelError(nameof(Player.JerseyNumber), "Toto číslo dresu už v týmu má jiný hráč.");
            }
        }

        // seznam tymu pro <select>
        private void FillTeams()
        {
            ViewBag.Teams = new SelectList(teamService.GetAll(), nameof(Team.Id), nameof(Team.Name));
        }
    }
}
