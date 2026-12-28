using GemManagementSystem.Context;
using GemManagementSystem.Entities;
using GemManagementSystem.Repositories.Classes;
using GemManagementSystem.Repositories.Interfaces;
using GemManagementSystem.Services.Interfaces;
using GemManagementSystem.ViewModels.Plans;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GemManagementSystem.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanService _planService;

        public PlansController(
            IPlanService planService
            )
        {
            _planService = planService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct =default)
        {
           var planViewModels = await _planService.GetAllPlansAsync(ct);
            return View(planViewModels);
        }


        [HttpGet]
        public async Task<IActionResult> Edit (int id , CancellationToken ct = default)
        {
           var viewModle = await _planService.GetPlanToUpdateAsync(id, ct);
            if(viewModle is null)
            {
                TempData["ErrorMessage"] = "This Plan can't Be updated";
                return RedirectToAction("Index");
            }
            return View(viewModle);
        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit (int id , EditPlanViewModle updatedPlan, CancellationToken ct = default)
        {

            if (!ModelState.IsValid) return View(updatedPlan);

            var result = await _planService.UpdatePlanAsync(id, updatedPlan, ct);

            if (result)
            {
                TempData["SuccessMessage"] = "Plan Updated Successfully";
                return RedirectToAction("Index");
            }
            else
            {
                ModelState.AddModelError(string.Empty, "Plan Failed To Updated!");
                return View(updatedPlan);
            }
        
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> ToggleStatus(int id, CancellationToken ct = default)
        {
            var result = await _planService.ToggleActivationAsync(id, ct);
            if (result) TempData["SuccessMessage"] = "Plan Status Changed";
            else TempData["ErrorMessage"] = "Failed To Changed Plan Status";
            return RedirectToAction("Index");
        }
    
    }
}
