using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Constants;

namespace UTB.SportTeam.Web.Controllers
{
    /// <summary>
    /// Hrac vidi nadchazejici treninky sveho tymu a sam potvrzuje ucast nebo se omlouva.
    /// </summary>
    [Authorize(Roles = RoleNames.Hrac)]
    public class MyTrainingsController : Controller
    {
        private readonly IUserService userService;
        private readonly ITrainingService trainingService;
        private readonly ILogger<MyTrainingsController> logger;

        public MyTrainingsController(IUserService userService, ITrainingService trainingService, ILogger<MyTrainingsController> logger)
        {
            this.userService = userService;
            this.trainingService = trainingService;
            this.logger = logger;
        }

        public async Task<IActionResult> Index()
        {
            int? playerId = await userService.GetPlayerIdAsync(User.Identity!.Name!);
            if (playerId == null)
            {
                return View("~/Views/MyStats/NotLinked.cshtml");
            }

            return View(trainingService.GetUpcomingForPlayer(playerId.Value));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Respond(int trainingId, bool willAttend, string? note)
        {
            int? playerId = await userService.GetPlayerIdAsync(User.Identity!.Name!);
            if (playerId == null)
            {
                return View("~/Views/MyStats/NotLinked.cshtml");
            }

            string? error = trainingService.SetPlayerResponse(playerId.Value, trainingId, willAttend, note);
            if (error != null)
            {
                TempData["Error"] = error;
            }
            else
            {
                logger.LogInformation("Hrac {UserName} {Action} trenink Id {TrainingId}",
                    User.Identity?.Name, willAttend ? "potvrdil" : "se omluvil z", trainingId);
                TempData["Message"] = willAttend ? "Účast byla potvrzena." : "Omluva byla odeslána.";
            }
            return RedirectToAction(nameof(Index));
        }
    }
}
