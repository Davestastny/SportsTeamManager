using Microsoft.EntityFrameworkCore;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;
using UTB.SportTeam.Infrastructure.Database;

namespace UTB.SportTeam.Infrastructure.Repository
{
    public class TeamRepository : Repository<Team, int>, ITeamRepository
    {
        public TeamRepository(SportTeamDbContext context) : base(context)
        {
        }

        public Team? GetWithDetails(int id)
        {
            return dbSet.Include(t => t.Players).ThenInclude(p => p.MatchStats)
                        .Include(t => t.Players).ThenInclude(p => p.TrainingAttendances)
                        .Include(t => t.Trainings)
                        .Include(t => t.Matches)
                        .AsSplitQuery()
                        .FirstOrDefault(t => t.Id == id);
        }
    }
}
