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
    }
}
