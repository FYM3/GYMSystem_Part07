using GYMSystem_Part07.Context;
using GYMSystem_Part07.Entites;
using GYMSystem_Part07.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace GYMSystem_Part07.Repositories.Classes
{
    public class TrainerRepository : GenericRepository<Trainer>, ITrainerRepository
    {
        private readonly GymDBContext gymDBContext;

        public TrainerRepository(GymDBContext gymDBContext) :base(gymDBContext)
        {
            this.gymDBContext = gymDBContext;
        }

    }
}
