using UTB.SportTeam.Application.ViewModels;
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
        Training? GetWithTeam(int id);

        // dochazka hracu na treninku
        IList<TrainingAttendance> GetAttendances(int trainingId);
        TrainingAttendance? GetAttendance(int id);
        void AddAttendance(TrainingAttendance attendance);
        void EditAttendance(TrainingAttendance attendance);
        bool DeleteAttendance(int id);
        bool AttendanceExists(TrainingAttendance attendance);

        // hrac - nadchazejici treninky jeho tymu a vlastni omluva / potvrzeni ucasti
        IList<MyTrainingViewModel> GetUpcomingForPlayer(int playerId);

        // vraci chybovou hlasku, nebo null kdyz se odpoved ulozila
        string? SetPlayerResponse(int playerId, int trainingId, bool willAttend, string? note);
    }
}
