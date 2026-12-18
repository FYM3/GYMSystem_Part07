using GYMSystem_Part07.ViewModels.Member;
using GYMSystem_Part07.ViewModels.Trainers;

namespace GYMSystem_Part07.Services.Interfaces
{
    public interface ITrainerService
    {
        Task<IEnumerable<TrainerViewModel>> GetAllTrainersAsync(CancellationToken ct = default);
        Task<TrainerViewModel?> GetTrainerDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddTrainerAsync(CreateTrainerViewModel model, CancellationToken ct = default);
        Task<TrainerToUpdateViewModel> GetTrainerToUpdateAsync(int Id, CancellationToken ct = default);
        Task<bool> UpdateTrainerAsync(int Id, TrainerToUpdateViewModel model, CancellationToken ct = default);
        Task<bool> DeleteTrainerAsync(int Id, CancellationToken ct = default);
    }
}
