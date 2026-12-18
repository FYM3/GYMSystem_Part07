using AutoMapper;
using AutoMapper.Execution;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Classes;
using GYMSystem_Part07.Repositories.Interfaces;
using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.Session;

namespace GYMSystem_Part07.Services.Classes
{
    public class SessionService : ISessionService
    {
        private readonly ISessionRepository sessionRepository;
        private readonly IMapper mapper;

        public SessionService(ISessionRepository sessionRepository, IMapper mapper)
        {
            this.sessionRepository = sessionRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<SessionViewModel>> GetAllSessionsAsync(CancellationToken ct = default)
        {
            var session = await sessionRepository.GetAllAsync(ct);

            var sessionVM = mapper.Map<IEnumerable<SessionViewModel>>(session);

            return sessionVM;
        }

        public async Task<SessionViewModel?> GetSessionDetailsAsync(int id, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetByIdWithTrainerAsync(id, ct);

            if (session is null)
                return null;

            var sessionVM = mapper.Map<SessionViewModel>(session);
            sessionVM.TrainerName = session.Trainer?.Name ?? "Unassigned";

            return sessionVM;
        }

        public async Task<bool> AddSessionAsync(CreateSessionViewModel model, CancellationToken ct = default)
        {
            if (model.EndDate <= model.StartDate)
                return false;

            var newsession = mapper.Map<Session>(model);

            return await sessionRepository.AddAsync(newsession, ct) > 0;
        }

        public async Task<UpdateSessionViewModel?> GetSessionToUpdateAsync(int Id, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetByIdWithTrainerAsync(Id, ct);

            var sessionVM = mapper.Map<UpdateSessionViewModel>(session);

            return sessionVM;
        }

        public async Task<bool> UpdateSessionAsync(int Id, UpdateSessionViewModel model, CancellationToken ct = default)
        {
            var seession = await sessionRepository.GetFirstOrDefault(exp => exp.Id == Id, ct);

            if (seession == null)
                return false;

            mapper.Map(model, seession);

            return await sessionRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> DeleteSessionAsync(int Id, CancellationToken ct = default)
        {
            var session = await sessionRepository.GetFirstOrDefault(X => X.Id == Id, ct);

            if (session is null)
                return false;

            return await sessionRepository.DeleteAsync(session, ct) > 0;
        }
    }
}
