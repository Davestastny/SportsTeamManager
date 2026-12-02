using Microsoft.EntityFrameworkCore;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;
using UTB.SportTeam.Infrastructure.Database;

namespace UTB.SportTeam.Infrastructure.Repository
{
    public class TrainingAttendanceRepository : Repository<TrainingAttendance, int>, ITrainingAttendanceRepository
    {
        public TrainingAttendanceRepository(SportTeamDbContext context) : base(context)
        {
        }

        public IList<TrainingAttendance> GetForTraining(int trainingId)
        {
            return dbSet.Include(a => a.Player)
                        .Where(a => a.TrainingId == trainingId)
                        .OrderBy(a => a.Player!.LastName)
                        .ToList();
        }

        public IList<TrainingAttendance> GetForPlayer(int playerId)
        {
            return dbSet.Include(a => a.Training)
                        .Where(a => a.PlayerId == playerId)
                        .OrderByDescending(a => a.Training!.StartTime)
                        .ToList();
        }
    }
}
