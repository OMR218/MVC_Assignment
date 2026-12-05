using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MVC_Assignment.Contexts;
using MVC_Assignment.Entities;
using MVC_Assignment.Repositories.Classes;
using MVC_Assignment.Repositories.Interfaces;
using MVC_Assignment.ViewModels;

namespace MVC_Assignment.Controllers
{
    public class PlansController : Controller
    {
        private readonly IPlanRepository _planRepository;
        private readonly IMembershipRepository _membershipRepository;
        public PlansController(IPlanRepository planRepository, IMembershipRepository membershipRepository)
        {
            _planRepository = planRepository;
            _membershipRepository = membershipRepository;
        }


        [HttpGet]
        public async Task<IActionResult> Index(CancellationToken ct = default)
        {
            //using GymDbContext context = new GymDbContext();
            //var plans = await context.Plans.ToListAsync();


            var plans = await _planRepository.GetAllPlansAsync();

            var planViewModels = plans.Select(p => new PlanViewModel
            {
                Id = p.Id,
                Description = p.Description,
                DurationDays = p.DurationDays,
                Price = p.Price,
                IsActive = p.IsActive
            }).ToList();

            return View(planViewModels);
        }


        [HttpGet]
        public async Task<IActionResult> Edit(int id, CancellationToken ct = default)
        {
            var plan = await _planRepository.GetById(id, ct);
            if (plan == null || !plan.IsActive)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive.";
                return RedirectToAction("Index");
            }

            var flag = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (flag)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan as there are active memberships associated with it.";
                return RedirectToAction("Index");
            }

            var planViewModel = new EditPlanViewModel()
            {
                PlanName = plan.Name,
                Price = plan.Price,
                Description = plan.Description,
                DurationDays = plan.DurationDays
            };

            return View(planViewModel);

        }

        [ValidateAntiForgeryToken]
        [HttpPost]
        public async Task<IActionResult> Edit(int id, EditPlanViewModel plan, CancellationToken ct = default)
        {
            if (!ModelState.IsValid) return View(plan); // Server Side Validation
            var planFromDb = await _planRepository.GetById(id, ct);
            if (planFromDb == null || !planFromDb.IsActive)
            {
                TempData["ErrorMessage"] = "Plan not found or is inactive.";
                return RedirectToAction("Index");
            }

            var flag = await _membershipRepository.AnyAsync(m => m.PlanId == id && m.EndDate > DateTime.Now, ct);

            if (flag)
            {
                TempData["ErrorMessage"] = "Cannot edit this plan as there are active memberships associated with it.";
                return RedirectToAction("Index");
            }

            planFromDb.Price = plan.Price;
            planFromDb.Description = plan.Description;
            planFromDb.DurationDays = plan.DurationDays;
            planFromDb.UpdatedAt = DateTime.Now;

            // Save changes to the database
            var result = await _planRepository.UpdateAsync(ct);
            if (result > 0)
            {
                TempData["SuccessMessage"] = "Plan updated successfully!";
                return RedirectToAction("Index");
            }

            ModelState.AddModelError("", "Failed to update the plan!");
            return View(plan);
        }
    }
}
