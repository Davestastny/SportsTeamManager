using UTB.SportTeam.Domain.Entities;

namespace UTB.SportTeam.Application.Abstraction
{
    public interface ITrainingService
    {
        IList<Training> GetAll();
        Training? GetById(int id);
        void Create(Training training);
        void Edit(Training training);
        bool Delete(int id);
    }
}
