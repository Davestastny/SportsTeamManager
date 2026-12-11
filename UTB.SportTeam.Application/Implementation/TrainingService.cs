using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;

namespace UTB.SportTeam.Application.Implementation
{
    public class TrainingService : ITrainingService
    {
        private readonly ITrainingRepository trainingRepository;
        private readonly ITrainingAttendanceRepository attendanceRepository;

        public TrainingService(ITrainingRepository trainingRepository, ITrainingAttendanceRepository attendanceRepository)
        {
            this.trainingRepository = trainingRepository;
            this.attendanceRepository = attendanceRepository;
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

        public bool AttendanceExists(TrainingAttendance attendance)
        {
            // hrac uz ma na tomto treninku jiny zaznam dochazky
            return attendanceRepository.GetAll(a => a.TrainingId == attendance.TrainingId
                                                 && a.PlayerId == attendance.PlayerId
                                                 && a.Id != attendance.Id).Any();
        }
    }
}
