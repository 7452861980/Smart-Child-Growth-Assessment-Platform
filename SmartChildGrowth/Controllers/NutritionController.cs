using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartChildGrowth.Data;
using SmartChildGrowth.Models;
using SmartChildGrowth.Services;
using SmartChildGrowth.ViewModels;

namespace SmartChildGrowth.Controllers
{
    [Authorize]
    public class NutritionController : Controller
    {
        private readonly InMemoryDataStore _store;
        private readonly NutritionAdvisorService _advisorService;

        public NutritionController(InMemoryDataStore store, NutritionAdvisorService advisorService)
        {
            _store = store;
            _advisorService = advisorService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public IActionResult Index(int? childId)
        {
            return View(BuildViewModel(childId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SubmitAssessment([Bind(Prefix = "NewAssessment")] NutritionRecord model)
        {
            var child = _store.Children.FirstOrDefault(c => c.Id == model.ChildId && c.ParentId == CurrentUserId);
            if (child == null) return NotFound();

            if (!ModelState.IsValid)
            {
                var vm = BuildViewModel(model.ChildId);
                vm.NewAssessment = model;
                return View("Index", vm);
            }

            if (model.FruitServings > 0 || model.VegetableServings > 0)
                model.FruitVegServings = model.FruitServings + model.VegetableServings;

            var (score, guidance) = _advisorService.EvaluateNutrition(model, child);
            model.Id = _store.NextNutritionId();
            model.Child = child;
            model.NutritionScore = score;
            model.GuidanceSummary = guidance;

            _store.NutritionRecords.Add(model);

            if (!string.IsNullOrWhiteSpace(model.AllergiesNoted))
                child.KnownAllergies = model.AllergiesNoted;

            TempData["Success"] = $"Nutrition assessment saved! Daily Wellness Score: {score}/100.";
            return RedirectToAction(nameof(Index), new { childId = child.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteAssessment(int id)
        {
            var rec = _store.NutritionRecords
                .FirstOrDefault(n => n.Id == id && _store.Children.Any(c => c.Id == n.ChildId && c.ParentId == CurrentUserId));

            if (rec == null) return NotFound();

            int childId = rec.ChildId;
            _store.NutritionRecords.Remove(rec);
            TempData["Success"] = "Nutrition record deleted.";
            return RedirectToAction(nameof(Index), new { childId });
        }

        private NutritionViewModel BuildViewModel(int? childId)
        {
            var children = _store.Children
                .Where(c => c.ParentId == CurrentUserId)
                .OrderBy(c => c.FullName)
                .ToList();

            var selected = childId.HasValue
                ? children.FirstOrDefault(c => c.Id == childId.Value)
                : children.FirstOrDefault();

            var vm = new NutritionViewModel
            {
                Children = children,
                SelectedChild = selected
            };

            if (selected != null)
            {
                vm.NewAssessment = new NutritionRecord
                {
                    ChildId = selected.Id,
                    AssessmentDate = DateTime.Today,
                    AllergiesNoted = selected.KnownAllergies
                };

                vm.PastAssessments = _store.NutritionRecords
                    .Where(n => n.ChildId == selected.Id)
                    .OrderByDescending(n => n.AssessmentDate)
                    .ToList();

                var ageGroup = selected.AgeGroupLabel;
                vm.Recommendations = _store.NutritionRecommendations
                    .Where(r => r.IsActive && (r.AgeGroup == "All" || r.AgeGroup == ageGroup))
                    .ToList();
            }

            return vm;
        }
    }
}
