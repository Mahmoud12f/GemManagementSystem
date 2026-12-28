using GemManagementSystem.Context;
using GemManagementSystem.Entities;
using GemManagementSystem.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace GemManagementSystem.Repositories.Classes
{
    public class MemberRepository : IMemberRepository
    {
        private readonly GymDbContext _dbContext;

        public MemberRepository(GymDbContext dbContext)
        {
            _dbContext = dbContext;
        }
        public async Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default)
        {
           return await _dbContext.Members.AsNoTracking().ToListAsync(ct);
        }

        public async Task<Member?> GetByIdAsync(int id, CancellationToken ct = default)
        {
           return await _dbContext.Members.FindAsync(id, ct);
        }
    }
}
