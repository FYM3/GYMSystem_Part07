using GYMSystem_Part07.Repositories.Interfaces;
using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.Analytical;

namespace GYMSystem_Part07.Services.Classes
{
    public class AnalyticalService : IAnalyticalService
    {
        private readonly IMemberRepository memberRepository;
        private readonly ITrainerRepository trainerRepository;
        private readonly IPlanRepository planRepository;
        private readonly ISessionRepository sessionRepository;
        private readonly IMemberShipRepository memberShipRepository;

        public AnalyticalService(IMemberRepository memberRepository,
                                 ITrainerRepository trainerRepository,
                                 IPlanRepository planRepository,
                                 ISessionRepository sessionRepository,
                                 IMemberShipRepository memberShipRepository)
        {
            this.memberRepository = memberRepository;
            this.trainerRepository = trainerRepository;
            this.planRepository = planRepository;
            this.sessionRepository = sessionRepository;
            this.memberShipRepository = memberShipRepository;
        }

        public async Task<AnalyticsViewModel> GetAnalyticalDataAsync(CancellationToken ct = default)
        {
            var activePlans = await planRepository.GetAllPlansAsync(X => X.IsActive, ct);

            return new AnalyticsViewModel
            {
                TotalMembers = await memberRepository.CountAsync(null, ct),
                TotalTrainers = await trainerRepository.CountAsync(null, ct),
                ActiveMembers = await memberRepository.CountAsync(X => X.MemberSubscription.Any(S => S.StartDate <= DateTime.Now && S.EndDate > DateTime.Now)),
                UpcomingSessions = await sessionRepository.CountAsync(X => X.StartDate > DateTime.Now),
                OngoingSessions = await sessionRepository.CountAsync(X => X.StartDate <= DateTime.Now && X.EndDate > DateTime.Now),
                CompletedSessions = await sessionRepository.CountAsync(X => X.EndDate < DateTime.Now),
                ActivePlans = activePlans.Count()
            };
        }
    }
}
