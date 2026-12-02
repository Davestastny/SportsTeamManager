using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Domain.Entities.Interfaces.Repository
{
    public interface ITrainingAttendanceRepository : IRepository<TrainingAttendance, int>
    {
        IList<TrainingAttendance> GetForTraining(int trainingId);
        IList<TrainingAttendance> GetForPlayer(int playerId);
    }
}
