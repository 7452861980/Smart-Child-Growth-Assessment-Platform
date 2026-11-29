using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartChildGrowth.Data;
using SmartChildGrowth.ViewModels;

namespace SmartChildGrowth.Controllers
{
    [Authorize]
    public class MealPlannerController : Controller
    {
        private readonly InMemoryDataStore _store;

        public MealPlannerController(InMemoryDataStore store)
        {
            _store = store;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public IActionResult Index(int? childId, string? dietType, string? mealType, string? ageGroup, bool hideAllergens = true)
        {
            var children = _store.Children
                .Where(c => c.ParentId == CurrentUserId)
                .OrderBy(c => c.FullName)
                .ToList();

            var selected = childId.HasValue
                ? children.FirstOrDefault(c => c.Id == childId.Value)
                : children.FirstOrDefault();

            string effectiveDiet = dietType ?? (selected?.DietaryPreference == "Vegetarian" ? "Vegetarian" : "All");
            string effectiveAge = ageGroup ?? (selected != null ? selected.AgeGroupLabel : "All");
            string effectiveMeal = mealType ?? "All";

            var mealQuery = _store.MealPlans.Where(m => m.IsActive);
            var foodQuery = _store.FoodItems.Where(f => f.IsActive);

            if (effectiveDiet != "All")
            {
                mealQuery = mealQuery.Where(m => m.DietType == effectiveDiet);
                foodQuery = foodQuery.Where(f => f.DietType == effectiveDiet);
            }

            if (effectiveMeal != "All")
                mealQuery = mealQuery.Where(m => m.MealType == effectiveMeal);

            if (effectiveAge != "All")
            {
                mealQuery = mealQuery.Where(m => m.AgeGroup == effectiveAge || m.AgeGroup == "All");
                foodQuery = foodQuery.Where(f => f.AgeGroup == effectiveAge || f.AgeGroup == "All");
            }

            var meals = mealQuery.OrderBy(m => m.MealType).ToList();
            var foods = foodQuery.OrderBy(f => f.Category).ToList();

            if (hideAllergens && selected != null && !string.IsNullOrWhiteSpace(selected.KnownAllergies)
                && !selected.KnownAllergies.Equals("None", StringComparison.OrdinalIgnoreCase))
            {
                var allergyTokens = selected.KnownAllergies
                    .Split(new[] { ',', ';', '/' }, StringSplitOptions.RemoveEmptyEntries)
                    .Select(a => a.Trim().ToLowerInvariant())
                    .Where(a => a.Length > 1)
                    .ToList();

                if (allergyTokens.Count > 0)
                {
                    meals = meals.Where(m => !allergyTokens.Any(tok =>
                        (m.AllergenTags ?? "").ToLowerInvariant().Contains(tok) ||
                        m.FoodItemsDescription.ToLowerInvariant().Contains(tok))).ToList();

                    foods = foods.Where(f => !allergyTokens.Any(tok =>
                        (f.AllergenInfo ?? "").ToLowerInvariant().Contains(tok) ||
                        f.Name.ToLowerInvariant().Contains(tok))).ToList();
                }
            }

            return View(new MealPlannerViewModel
            {
                Children = children,
                SelectedChild = selected,
                SelectedDietType = effectiveDiet,
                SelectedMealType = effectiveMeal,
                SelectedAgeGroup = effectiveAge,
                HideAllergens = hideAllergens,
                MealPlans = meals,
                FoodItems = foods
            });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateAllergies(int childId, string? knownAllergies, string dietaryPreference)
        {
            var child = _store.Children.FirstOrDefault(c => c.Id == childId && c.ParentId == CurrentUserId);
            if (child == null) return NotFound();

            child.KnownAllergies = string.IsNullOrWhiteSpace(knownAllergies) ? "None" : knownAllergies.Trim();
            child.DietaryPreference = dietaryPreference;

            TempData["Success"] = $"Saved allergy and dietary preferences for {child.FullName}.";
            return RedirectToAction(nameof(Index), new { childId });
        }
    }
}
