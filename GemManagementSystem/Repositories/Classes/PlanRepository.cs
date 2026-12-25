using GemManagementSystem.Context;
using GemManagementSystem.Entities;
using GemManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GemManagementSystem.Repositories.Classes
{
    public class PlanRepository : IPlanRepository
    {
        private readonly GymDbContext _dbContext;

        public PlanRepository(GymDbContext dbContext) 
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Plan>> GetAllAsync(CancellationToken ct = default)
        {
          return await  _dbContext.Plans.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Plan?> GetByIdAsync(int id, CancellationToken ct = default)
        {
           return await _dbContext.Plans.FindAsync(id, ct);
        }
    }
}
