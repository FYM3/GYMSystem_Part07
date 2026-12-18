using GYMSystem_Part07.Entites;
using Microsoft.EntityFrameworkCore;
using System.Reflection;

namespace GYMSystem_Part07.Context
{
    public class GymDBContext : DbContext
    {
        public GymDBContext(DbContextOptions<GymDBContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

        }

        #region DbSets

          public DbSet<Member> Members { get; set; } = default!;
          public DbSet<Plan> Plans { get; set; } = default!;
          public DbSet<Session> Sessions { get; set; } = default!;
          public DbSet<Trainer> Trainers { get; set; } = default!;
          public DbSet<MemberShip> MemberShips { get; internal set; }

        #endregion
    }
}
