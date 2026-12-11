using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Domain.Entities.Interfaces.Repository
{
    public interface ITrainingRepository : IRepository<Training, int>
    {
        IList<Training> GetAllWithTeam();
        Training? GetWithTeam(int id);
    }
}
