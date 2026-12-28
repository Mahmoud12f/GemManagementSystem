using GemManagementSystem.Entities;

namespace GemManagementSystem.Repositories.Interfaces
{
    public interface IMemberRepository
    {
       Task<IEnumerable<Member>> GetAllAsync(CancellationToken ct = default);

       Task<Member?> GetByIdAsync(int id, CancellationToken ct = default);
    
    }
}
