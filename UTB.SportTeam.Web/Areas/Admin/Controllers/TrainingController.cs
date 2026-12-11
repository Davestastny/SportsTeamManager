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
    public class TrainingController : Controller
    {
        private readonly ITrainingService trainingService;
        private readonly ITeamService teamService;

        public TrainingController(ITrainingService trainingService, ITeamService teamService)
        {
            this.trainingService = trainingService;
            this.teamService = teamService;
        }

        public IActionResult Index()
        {
            return View(trainingService.GetAll());
        }

        // detail treninku = seznam dochazky
        public IActionResult Details(int id)
        {
            Training? training = trainingService.GetWithTeam(id);
            if (training == null)
            {
                return NotFound();
            }

            ViewBag.Attendances = trainingService.GetAttendances(id);
            return View(training);
        }

        [HttpGet]
        public IActionResult Create()
        {
            FillTeams();
            // vychozi hodnoty - zitra v 17:30, 90 minut
            return View(new Training { StartTime = DateTime.Today.AddDays(1).AddHours(17.5), DurationMinutes = 90 });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Training training)
        {
            if (!ModelState.IsValid)
            {
                FillTeams();
                return View(training);
            }

            trainingService.Create(training);
            TempData["Message"] = "Trénink byl naplánován.";
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            Training? training = trainingService.GetById(id);
            if (training == null)
            {
                return NotFound();
            }

            FillTeams();
            return View(training);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Training training)
        {
            if (!ModelState.IsValid)
            {
                FillTeams();
                return View(training);
            }

            trainingService.Edit(training);
            TempData["Message"] = "Trénink byl upraven.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            if (!trainingService.Delete(id))
            {
                return NotFound();
            }

            TempData["Message"] = "Trénink byl zrušen.";
            return RedirectToAction(nameof(Index));
        }

        private void FillTeams()
        {
            ViewBag.Teams = new SelectList(teamService.GetAll(), nameof(Team.Id), nameof(Team.Name));
        }
    }
}
