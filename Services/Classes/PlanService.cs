using GYMSystem_Part07.Repositories.Classes;
using GYMSystem_Part07.Repositories.Interfaces;
using GYMSystem_Part07.Services.Interfaces;
using GYMSystem_Part07.ViewModels.Plan;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace GYMSystem_Part07.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository planRepository;
        private readonly IMemberShipRepository memberShipRepository;

        public PlanService(IPlanRepository planRepository, IMemberShipRepository memberShipRepository)
        {
            this.planRepository = planRepository;
            this.memberShipRepository = memberShipRepository;
        }

        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var Plans = await planRepository.GetAllPlansAsync();

            var PlanVM = Plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Price = p.Price,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive
            });

            return PlanVM;
        }

        public async Task<EditPlanViewModel?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await planRepository.GetPlanByIdAsync(id, ct);

            if (plan == null || !plan.IsActive)
                // Error Message
                return null;

            var HasMemberShip = await memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (HasMemberShip)
                // Error Message
                return null;

            EditPlanViewModel planViewModel = new EditPlanViewModel
            {
                Name = plan.Name,
                Description = plan.Description,
                Price = plan.Price,
                DurationDays = plan.DurationDays
            };

            return planViewModel;
        }

        public async Task<bool?> UpdatePlanAsync(int Id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            var palnDB = await planRepository.GetPlanByIdAsync(Id, ct);

            if (palnDB == null || !palnDB.IsActive)
                // Error Message
                return false;

            var HasMemberShip = await memberShipRepository.AnyAsync(M => M.PlanId == Id && M.EndDate > DateTime.Now, ct);

            if (HasMemberShip)
                // Error Message
                return false;

            palnDB.Price = plan.Price;
            palnDB.Description = plan.Description;
            palnDB.DurationDays = plan.DurationDays;
            palnDB.UpdatedAt = DateTime.Now;

            var result = await planRepository.UpdateAsync(ct);

            return result > 0 ? true : false;
        }

        public async Task<bool> TogglePlanStatusAsync(int id, CancellationToken ct = default)
        {
            var plan = planRepository.GetPlanByIdAsync(id, ct).Result;

            if (plan == null)
                return false;

            var HasMemberShip = await memberShipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);

            if (HasMemberShip)
                return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdatedAt = DateTime.Now;

            var result = await planRepository.UpdateAsync(ct);

            return result > 0 ? true : false;
        }
    }
}
