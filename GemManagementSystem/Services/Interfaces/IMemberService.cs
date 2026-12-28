using GemManagementSystem.ViewModels.Members;

namespace GemManagementSystem.Services.Interfaces
{
    public interface IMemberService
    {
       Task<IEnumerable<MemberViewModel>> GetAllMemberAsync(CancellationToken ct = default);
       Task<MemberDetailsViewModel?> GetMemberDetailsAsync(int id, CancellationToken ct = default);
    }
}
