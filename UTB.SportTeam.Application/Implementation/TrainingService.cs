using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Application.ViewModels;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;

namespace UTB.SportTeam.Application.Implementation
{
    public class TrainingService : ITrainingService
    {
        private readonly ITrainingRepository trainingRepository;
        private readonly ITrainingAttendanceRepository attendanceRepository;
        private readonly IPlayerRepository playerRepository;

        public TrainingService(ITrainingRepository trainingRepository,
                               ITrainingAttendanceRepository attendanceRepository,
                               IPlayerRepository playerRepository)
        {
            this.trainingRepository = trainingRepository;
            this.attendanceRepository = attendanceRepository;
            this.playerRepository = playerRepository;
        }

        public IList<Training> GetAll()
        {
            return trainingRepository.GetAllWithTeam();
        }

        public Training? GetById(int id)
        {
            return trainingRepository.GetById(id);
        }

        public void Create(Training training)
        {
            trainingRepository.Add(training);
        }

        public void Edit(Training training)
        {
            trainingRepository.Edit(training);
        }

        public bool Delete(int id)
        {
            Training? training = trainingRepository.GetById(id);
            if (training == null)
            {
                return false;
            }

            trainingRepository.Delete(training);
            return true;
        }

        public Training? GetWithTeam(int id)
        {
            return trainingRepository.GetWithTeam(id);
        }

        public IList<TrainingAttendance> GetAttendances(int trainingId)
        {
            return attendanceRepository.GetForTraining(trainingId);
        }

        public TrainingAttendance? GetAttendance(int id)
        {
            return attendanceRepository.GetById(id);
        }

        public void AddAttendance(TrainingAttendance attendance)
        {
            attendanceRepository.Add(attendance);
        }

        public void EditAttendance(TrainingAttendance attendance)
        {
            attendanceRepository.Edit(attendance);
        }

        public bool DeleteAttendance(int id)
        {
            TrainingAttendance? attendance = attendanceRepository.GetById(id);
            if (attendance == null)
            {
                return false;
            }

            attendanceRepository.Delete(attendance);
            return true;
        }

        public IList<MyTrainingViewModel> GetUpcomingForPlayer(int playerId)
        {
            Player? player = playerRepository.GetById(playerId);
            if (player == null)
            {
                return new List<MyTrainingViewModel>();
            }

            DateTime now = DateTime.Now;
            List<Training> trainings = trainingRepository.GetAll(t => t.TeamId == player.TeamId && t.StartTime >= now)
                                                         .OrderBy(t => t.StartTime)
                                                         .ToList();

            // dosavadni odpovedi hrace na tyto treninky
            List<int> trainingIds = trainings.Select(t => t.Id).ToList();
            List<TrainingAttendance> attendances = attendanceRepository.GetAll(a => a.PlayerId == playerId
                                                                                 && trainingIds.Contains(a.TrainingId)).ToList();

            List<MyTrainingViewModel> result = new List<MyTrainingViewModel>();
            foreach (Training training in trainings)
            {
                TrainingAttendance? attendance = attendances.FirstOrDefault(a => a.TrainingId == training.Id);
                result.Add(new MyTrainingViewModel
                {
                    Training = training,
                    Status = attendance?.Status,
                    Note = attendance?.Note
                });
            }
            return result;
        }

        public string? SetPlayerResponse(int playerId, int trainingId, bool willAttend, string? note)
        {
            Player? player = playerRepository.GetById(playerId);
            Training? training = trainingRepository.GetById(trainingId);

            // hrac smi odpovidat jen na budouci treninky sveho tymu
            if (player == null || training == null || training.TeamId != player.TeamId)
            {
                return "Trénink neexistuje nebo nepatří vašemu týmu.";
            }
            if (training.StartTime < DateTime.Now)
            {
                return "Na trénink, který už proběhl, nelze odpovědět.";
            }
            if (!willAttend && string.IsNullOrWhiteSpace(note))
            {
                return "Při omluvě uveďte důvod.";
            }
            if (note != null && note.Length > 500)
            {
                return "Důvod může mít maximálně 500 znaků.";
            }

            AttendanceStatus status = willAttend ? AttendanceStatus.Present : AttendanceStatus.Excused;
            string? cleanNote = willAttend ? null : note!.Trim();

            TrainingAttendance? attendance = attendanceRepository.GetAll(a => a.TrainingId == trainingId && a.PlayerId == playerId)
                                                                 .FirstOrDefault();
            if (attendance == null)
            {
                attendanceRepository.Add(new TrainingAttendance
                {
                    TrainingId = trainingId,
                    PlayerId = playerId,
                    Status = status,
                    Note = cleanNote
                });
            }
            else
            {
                attendance.Status = status;
                attendance.Note = cleanNote;
                attendance.PerformanceRating = null; // hodnoceni zada trener az po treninku
                attendanceRepository.Edit(attendance);
            }
            return null;
        }

        public bool AttendanceExists(TrainingAttendance attendance)
        {
            // hrac uz ma na tomto treninku jiny zaznam dochazky
            return attendanceRepository.GetAll(a => a.TrainingId == attendance.TrainingId
                                                 && a.PlayerId == attendance.PlayerId
                                                 && a.Id != attendance.Id).Any();
        }
    }
}
