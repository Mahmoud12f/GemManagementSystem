using GemManagementSystem.Repositories.Classes;
using GemManagementSystem.Repositories.Interfaces;
using GemManagementSystem.Services.Interfaces;
using GemManagementSystem.ViewModels.Plans;

namespace GemManagementSystem.Services.Classes
{
    public class PlanService : IPlanService
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;

        public PlanService(
            IPlanRepository planRepository,
            IMembershipRepository membershipRepository
            )
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }




        public async Task<IEnumerable<PlanViewModel>> GetAllPlansAsync(CancellationToken ct = default)
        {
            var plans = await _planRepository.GetAllAsync(ct);

            var planViewModele = plans.Select(p => new PlanViewModel()
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                DurationDays = p.DurationDays,
                IsActive = p.IsActive,
                Price = p.Price
            });
            return planViewModele;
        }

        public async Task<EditPlanViewModle?> GetPlanToUpdateAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive) return null;

            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return null;

            var planViewMoodel = new EditPlanViewModle()
            {
                PlanName = plan.Name,
                Description = plan.Description,
                DurationDays = plan.DurationDays,
                Price = plan.Price
            };
            return planViewMoodel;
        }

        public async Task<bool> ToggleActivationAsync(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null ) return false;

            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            plan.IsActive = !plan.IsActive;
            plan.UpdateAt = DateTime.Now;
           return await _planRepository.UpdateAsync(ct) > 0;
        }

        public async Task<bool> UpdatePlanAsync(int id, EditPlanViewModle viewModel, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetByIdAsync(id, ct);

            if (plan is null || !plan.IsActive) return false;

            var flag = await _membershipRepository.AnyAsync(M => M.PlanId == id && M.EndDate > DateTime.Now, ct);
            if (flag) return false;

            plan.Price = viewModel.Price;
            plan.Description = viewModel.Description;
            plan.DurationDays = viewModel.DurationDays;
            plan.UpdateAt = DateTime.Now;

           var result = await _planRepository.UpdateAsync(ct);
            if (result > 0) return true;
            return false;
        }
    }
}
