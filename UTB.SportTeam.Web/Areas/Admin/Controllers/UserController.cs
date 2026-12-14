using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;
using UTB.SportTeam.Domain.Constants;
using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Web.Areas.Admin.Controllers
{
    /// <summary>
    /// Sprava uzivatelu - jen pro admina (trener k uzivatelum a rolim pristup nema).
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = RoleNames.Admin)]
    public class UserController : Controller
    {
        private readonly IUserService userService;
        private readonly IPlayerService playerService;
        private readonly ILogger<UserController> logger;

        public UserController(IUserService userService, IPlayerService playerService, ILogger<UserController> logger)
        {
            this.userService = userService;
            this.playerService = playerService;
            this.logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            return View(await userService.GetAllAsync());
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            UserViewModel? user = await userService.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            FillSelects();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(UserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                FillSelects();
                return View(model);
            }

            IList<string> errors = await userService.UpdateAsync(model);
            if (errors.Count > 0)
            {
                foreach (string error in errors)
                {
                    ModelState.AddModelError(string.Empty, error);
                }
                FillSelects();
                return View(model);
            }

            logger.LogInformation("{Admin} upravil uzivatele {UserName}, role {Role}", User.Identity?.Name, model.UserName, model.Role);
            TempData["Message"] = "Uživatel byl upraven.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Delete(int id)
        {
            UserViewModel? user = await userService.GetByIdAsync(id);
            if (user == null)
            {
                return NotFound();
            }

            // admin nesmi smazat sam sebe
            if (user.UserName == User.Identity?.Name)
            {
                TempData["Message"] = "Nemůžete smazat svůj vlastní účet.";
                return RedirectToAction(nameof(Index));
            }

            await userService.DeleteAsync(id);
            logger.LogInformation("{Admin} smazal uzivatele {UserName}", User.Identity?.Name, user.UserName);
            TempData["Message"] = "Uživatel byl smazán.";
            return RedirectToAction(nameof(Index));
        }

        private void FillSelects()
        {
            ViewBag.Roles = new SelectList(userService.GetRoleNames());
            ViewBag.Players = new SelectList(playerService.GetAll(), nameof(Player.Id), nameof(Player.FullName));
        }
    }
}
