using UTB.SportTeam.Application.Abstraction;
using UTB.SportTeam.Domain.Entities;
using UTB.SportTeam.Domain.Entities.Interfaces.Repository;

namespace UTB.SportTeam.Application.Implementation
{
    public class TrainingService : ITrainingService
    {
        private readonly ITrainingRepository trainingRepository;

        public TrainingService(ITrainingRepository trainingRepository)
        {
            this.trainingRepository = trainingRepository;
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
    }
}
