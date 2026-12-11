using Microsoft.EntityFrameworkCore;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;
using UTB.SportTeam.Infrastructure.Database;

namespace UTB.SportTeam.Infrastructure.Repository
{
    public class TrainingRepository : Repository<Training, int>, ITrainingRepository
    {
        public TrainingRepository(SportTeamDbContext context) : base(context)
        {
        }

        public IList<Training> GetAllWithTeam()
        {
            return dbSet.Include(t => t.Team)
                        .OrderByDescending(t => t.StartTime)
                        .ToList();
        }

        public Training? GetWithTeam(int id)
        {
            return dbSet.Include(t => t.Team)
                        .FirstOrDefault(t => t.Id == id);
        }
    }
}
