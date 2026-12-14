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
        private readonly IFileUploadService fileUploadService;
        private readonly ILogger<PlayerController> logger;

        public PlayerController(IPlayerService playerService, ITeamService teamService,
                                IFileUploadService fileUploadService, ILogger<PlayerController> logger)
        {
            this.playerService = playerService;
            this.teamService = teamService;
            this.fileUploadService = fileUploadService;
            this.logger = logger;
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
        public async Task<IActionResult> Create(Player player, IFormFile? photo)
        {
            ValidateJerseyNumber(player);
            ValidatePhoto(photo);
            if (!ModelState.IsValid)
            {
                FillTeams();
                return View(player);
            }

            if (photo != null)
            {
                player.PhotoPath = await fileUploadService.SaveImageAsync(photo, "uploads/players");
            }

            playerService.Create(player);
            logger.LogInformation("{User} pridal hrace {PlayerName} (Id {PlayerId})", User.Identity?.Name, player.FullName, player.Id);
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
        public async Task<IActionResult> Edit(Player player, IFormFile? photo)
        {
            ValidateJerseyNumber(player);
            ValidatePhoto(photo);
            if (!ModelState.IsValid)
            {
                FillTeams();
                return View(player);
            }

            // novou fotku ulozime, jinak zustane puvodni cesta (hidden pole ve formulari)
            if (photo != null)
            {
                player.PhotoPath = await fileUploadService.SaveImageAsync(photo, "uploads/players");
            }

            playerService.Edit(player);
            logger.LogInformation("{User} upravil hrace Id {PlayerId}", User.Identity?.Name, player.Id);
            TempData["Message"] = "Hráč byl upraven.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!playerService.Delete(id))
            {
                logger.LogWarning("Pokus o smazani neexistujiciho hrace Id {PlayerId}", id);
                return NotFound();
            }

            logger.LogInformation("{User} smazal hrace Id {PlayerId}", User.Identity?.Name, id);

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

        private void ValidatePhoto(IFormFile? photo)
        {
            if (photo == null)
            {
                return;
            }

            string? error = fileUploadService.Validate(photo);
            if (error != null)
            {
                ModelState.AddModelError("photo", error);
            }
        }

        // seznam tymu pro <select>
        private void FillTeams()
        {
            ViewBag.Teams = new SelectList(teamService.GetAll(), nameof(Team.Id), nameof(Team.Name));
        }
    }
}
