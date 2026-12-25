using GemManagementSystem.Entities;
using System.Linq.Expressions;

namespace GemManagementSystem.Repositories.Interfaces
{
    public interface IMembershipRepository
    {
        Task<bool> AnyAsync(Expression<Func<Membership, bool>> predicate, CancellationToken ct = default);
    }
}