using GemManagementSystem.ViewModels.Plans;

namespace GemManagementSystem.Services.Interfaces
{
    public interface IPlanService
    {
       Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default);

       Task<EditPlanViewModle?> GetPlanToUpdateAsync(int id, CancellationToken ct = default);

        Task<bool> UpdatePlanAsync(int id, EditPlanViewModle viewModel, CancellationToken ct = default);

        Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default);
    
    
    
    
    }
}
