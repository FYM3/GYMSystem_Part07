using GYMSystem_Part07.Entites;
using GYMSystem_Part07.ViewModels.Session;

namespace GYMSystem_Part07.Services.Interfaces
{
    public interface ISessionService
    {
        Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default);
        Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default);
        Task<bool> AddSessionAsync(CreateSessionViewModel model, CancellationToken ct = default);
        Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int Id, CancellationToken ct = default);
        Task<bool> UpdateSessionAsync(int Id, UpdateSessionViewModel model, CancellationToken ct = default);
        Task<bool> DeleteSessionAsync(int Id, CancellationToken ct = default);
    }
}
