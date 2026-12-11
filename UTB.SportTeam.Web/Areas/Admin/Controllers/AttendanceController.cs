using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Constants;
using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Web.Areas.Admin.Controllers
{
    /// <summary>
    /// Zapis dochazky a hodnoceni hracu na konkretnim treninku.
    /// </summary>
    [Area("Admin")]
    [Authorize(Roles = RoleNames.AdminOrTrener)]
    public class AttendanceController : Controller
    {
        private readonly ITrainingService trainingService;
        private readonly IPlayerService playerService;

        public AttendanceController(ITrainingService trainingService, IPlayerService playerService)
        {
            this.trainingService = trainingService;
            this.playerService = playerService;
        }

        [HttpGet]
        public IActionResult Create(int trainingId)
        {
            Training? training = trainingService.GetById(trainingId);
            if (training == null)
            {
                return NotFound();
            }

            FillPlayers(training.TeamId);
            return View(new TrainingAttendance { TrainingId = trainingId, Status = AttendanceStatus.Present });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(TrainingAttendance attendance)
        {
            Validate(attendance);
            if (!ModelState.IsValid)
            {
                FillPlayersForTraining(attendance.TrainingId);
                return View(attendance);
            }

            trainingService.AddAttendance(attendance);
            TempData["Message"] = "Docházka byla zapsána.";
            return RedirectToAction("Details", "Training", new { id = attendance.TrainingId });
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            TrainingAttendance? attendance = trainingService.GetAttendance(id);
            if (attendance == null)
            {
                return NotFound();
            }

            FillPlayersForTraining(attendance.TrainingId);
            return View(attendance);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(TrainingAttendance attendance)
        {
            Validate(attendance);
            if (!ModelState.IsValid)
            {
                FillPlayersForTraining(attendance.TrainingId);
                return View(attendance);
            }

            trainingService.EditAttendance(attendance);
            TempData["Message"] = "Docházka byla upravena.";
            return RedirectToAction("Details", "Training", new { id = attendance.TrainingId });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id, int trainingId)
        {
            if (!trainingService.DeleteAttendance(id))
            {
                return NotFound();
            }

            TempData["Message"] = "Záznam docházky byl smazán.";
            return RedirectToAction("Details", "Training", new { id = trainingId });
        }

        // serverova validace pravidel, ktera nejdou zapsat atributem
        private void Validate(TrainingAttendance attendance)
        {
            if (trainingService.AttendanceExists(attendance))
            {
                ModelState.AddModelError(nameof(TrainingAttendance.PlayerId), "Tento hráč už má na tréninku zapsanou docházku.");
            }

            if (attendance.Status != AttendanceStatus.Present && attendance.PerformanceRating.HasValue)
            {
                ModelState.AddModelError(nameof(TrainingAttendance.PerformanceRating), "Hodnotit lze jen přítomného hráče.");
            }
        }

        private void FillPlayersForTraining(int trainingId)
        {
            Training? training = trainingService.GetById(trainingId);
            FillPlayers(training?.TeamId ?? 0);
        }

        private void FillPlayers(int teamId)
        {
            ViewBag.Players = new SelectList(playerService.GetByTeam(teamId), nameof(Player.Id), nameof(Player.FullName));
        }
    }
}
