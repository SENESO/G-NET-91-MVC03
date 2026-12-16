using GymManagement.Repositories;
using GymManagement.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace GymManagement.Controllers
{
    public class PlanController : Controller
    {
        private readonly IPlanRepository _planRepository;

        public PlanController(IPlanRepository planRepository)
        {
            _planRepository = planRepository;
        }

        public IActionResult Index()
        {
            var plans = _planRepository.GetAll();
            return View(plans);
        }

        public IActionResult Details(int id)
        {
            if (id <= 0)
                return NotFound();

            var plan = _planRepository.GetById(id);
            if (plan == null)
                return NotFound();

            return View(plan);
        }

        public IActionResult Edit(int id)
        {
            if (id <= 0)
                return NotFound();

            var plan = _planRepository.GetById(id);
            if (plan == null)
                return NotFound();

            ViewData["Title"] = "Edit Plan";
            ViewBag.MaxDays = 365;

            var model = new UpdatePlanViewModel
            {
                Name = plan.Name,
                Price = plan.Price,
                DurationDays = plan.DurationDays,
                Description = plan.Description
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit([FromRoute] int id, UpdatePlanViewModel model)
        {
            if (!ModelState.IsValid)
            {
                ViewData["Title"] = "Edit Plan";
                ViewBag.MaxDays = 365;
                return View(model);
            }

            var plan = _planRepository.GetById(id);
            if (plan == null)
                return NotFound();

            plan.Price = model.Price;
            plan.DurationDays = model.DurationDays;
            plan.Description = model.Description ?? string.Empty;

            _planRepository.Update(plan);
            _planRepository.SaveChanges();

            TempData["SuccessMessage"] = "Plan updated successfully.";
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Activate(int id)
        {
            var plan = _planRepository.GetById(id);
            if (plan == null)
                return NotFound();

            plan.IsActive = !plan.IsActive;
            _planRepository.Update(plan);
            _planRepository.SaveChanges();

            TempData["SuccessMessage"] = plan.IsActive ? "Plan activated." : "Plan deactivated.";
            return RedirectToAction(nameof(Index));
        }
    }
}
