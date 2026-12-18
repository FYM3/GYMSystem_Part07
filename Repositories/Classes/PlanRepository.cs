using GYMSystem_Part07.Context;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDBContext context;

        public PlanRepository(GymDBContext dBContext)
        {
            this.context = dBContext;
        }

        public async Task<IEnumerable<Plan>> GetAllPlansAsync(Expression<Func<Plan, bool>>? exp = null, CancellationToken ct = default)
        {
            return exp is null ? await context.Plans.AsNoTracking().ToListAsync(ct) :
                                 await context.Plans.AsNoTracking().Where(exp).ToListAsync(ct);
        }

        public async Task<Plan?> GetPlanByIdAsync(int Id, CancellationToken ct = default)
        {
            return await context.Plans.FindAsync([Id], cancellationToken: ct);
        }

        public async Task<int> UpdateAsync(CancellationToken ct = default)
        {
            try
            {
                return await context.SaveChangesAsync(ct);

            }catch (Exception ex)
            {
                // Log the exception or handle it as needed
                //throw new Exception("An error occurred while updating the database.", ex);
                Console.WriteLine($"Error Message{ex.Message}");
                return 0;
            }

        }
    }
}
