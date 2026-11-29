using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartChildGrowth.Data;
using SmartChildGrowth.Models;
using SmartChildGrowth.ViewModels;

namespace SmartChildGrowth.Controllers
{
    [Authorize(Roles = "Admin")]
    public class AdminController : Controller
    {
        private readonly InMemoryDataStore _store;

        public AdminController(InMemoryDataStore store)
        {
            _store = store;
        }

        public IActionResult Index()
        {
            var users = _store.Users.OrderByDescending(u => u.CreatedAt).ToList();
            var userRows = users.Take(8).Select(u => new AdminUserRow
            {
                Id = u.Id,
                FullName = u.FullName,
                Email = u.Email,
                Role = u.Role,
                IsActive = u.IsActive,
                ChildrenCount = _store.Children.Count(c => c.ParentId == u.Id),
                CreatedAt = u.CreatedAt
            }).ToList();

            var vm = new AdminDashboardViewModel
            {
                TotalUsers = users.Count,
                TotalChildren = _store.Children.Count,
                TotalGrowthRecords = _store.GrowthRecords.Count,
                TotalNutritionRecords = _store.NutritionRecords.Count,
                TotalFoodItems = _store.FoodItems.Count,
                TotalMealPlans = _store.MealPlans.Count,
                TotalRecommendations = _store.NutritionRecommendations.Count,
                RecentUsers = userRows,
                RecentChildren = _store.Children.OrderByDescending(c => c.CreatedAt).Take(8).ToList()
            };

            return View(vm);
        }

        public IActionResult Users()
        {
            var list = _store.Users
                .OrderByDescending(u => u.CreatedAt)
                .Select(u => new AdminUserRow
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    Email = u.Email,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    ChildrenCount = _store.Children.Count(c => c.ParentId == u.Id),
                    CreatedAt = u.CreatedAt
                }).ToList();

            return View(list);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ToggleUserStatus(string id)
        {
            var user = _store.Users.FirstOrDefault(u => u.Id == id);
            if (user == null) return NotFound();

            if (user.Email.Equals(User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                TempData["Error"] = "You cannot deactivate your own active admin account.";
                return RedirectToAction(nameof(Users));
            }

            user.IsActive = !user.IsActive;
            TempData["Success"] = $"User {user.FullName} is now {(user.IsActive ? "Active" : "Inactive")}.";
            return RedirectToAction(nameof(Users));
        }

        public IActionResult Children()
        {
            var children = _store.Children.OrderByDescending(c => c.CreatedAt).ToList();
            foreach (var c in children)
            {
                c.Parent ??= _store.Users.FirstOrDefault(u => u.Id == c.ParentId);
                c.GrowthRecords = _store.GrowthRecords.Where(g => g.ChildId == c.Id).ToList();
                c.NutritionRecords = _store.NutritionRecords.Where(n => n.ChildId == c.Id).ToList();
            }
            return View(children);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteChild(int id)
        {
            var child = _store.Children.FirstOrDefault(c => c.Id == id);
            if (child == null) return NotFound();

            _store.GrowthRecords.RemoveAll(g => g.ChildId == child.Id);
            _store.NutritionRecords.RemoveAll(n => n.ChildId == child.Id);
            _store.Children.Remove(child);

            TempData["Success"] = $"Child record '{child.FullName}' removed.";
            return RedirectToAction(nameof(Children));
        }

        public IActionResult Foods()
        {
            var items = _store.FoodItems.OrderBy(f => f.Category).ThenBy(f => f.Name).ToList();
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveFood(FoodItem model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please complete all required food fields correctly.";
                return RedirectToAction(nameof(Foods));
            }

            if (model.Id == 0)
            {
                model.Id = _store.NextFoodId();
                _store.FoodItems.Add(model);
                TempData["Success"] = $"Food item '{model.Name}' added.";
            }
            else
            {
                var existing = _store.FoodItems.FirstOrDefault(f => f.Id == model.Id);
                if (existing != null)
                {
                    existing.Name = model.Name;
                    existing.Category = model.Category;
                    existing.DietType = model.DietType;
                    existing.AgeGroup = model.AgeGroup;
                    existing.KeyNutrients = model.KeyNutrients;
                    existing.CaloriesPerServing = model.CaloriesPerServing;
                    existing.ServingSize = model.ServingSize;
                    existing.Benefits = model.Benefits;
                    existing.AllergenInfo = model.AllergenInfo;
                    existing.IsActive = model.IsActive;
                    TempData["Success"] = $"Food item '{model.Name}' updated.";
                }
            }

            return RedirectToAction(nameof(Foods));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteFood(int id)
        {
            var item = _store.FoodItems.FirstOrDefault(f => f.Id == id);
            if (item != null)
            {
                _store.FoodItems.Remove(item);
                TempData["Success"] = $"Food item '{item.Name}' deleted.";
            }
            return RedirectToAction(nameof(Foods));
        }

        public IActionResult Recommendations()
        {
            var items = _store.NutritionRecommendations.OrderBy(r => r.AgeGroup).ToList();
            return View(items);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveRecommendation(NutritionRecommendation model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please provide valid recommendation details.";
                return RedirectToAction(nameof(Recommendations));
            }

            if (model.Id == 0)
            {
                model.Id = _store.NextRecId();
                _store.NutritionRecommendations.Add(model);
                TempData["Success"] = $"Recommendation '{model.Title}' added.";
            }
            else
            {
                var existing = _store.NutritionRecommendations.FirstOrDefault(r => r.Id == model.Id);
                if (existing != null)
                {
                    existing.Title = model.Title;
                    existing.AgeGroup = model.AgeGroup;
                    existing.FocusArea = model.FocusArea;
                    existing.RecommendationText = model.RecommendationText;
                    existing.PriorityLevel = model.PriorityLevel;
                    existing.IsActive = model.IsActive;
                    TempData["Success"] = $"Recommendation '{model.Title}' updated.";
                }
            }

            return RedirectToAction(nameof(Recommendations));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteRecommendation(int id)
        {
            var rec = _store.NutritionRecommendations.FirstOrDefault(r => r.Id == id);
            if (rec != null)
            {
                _store.NutritionRecommendations.Remove(rec);
                TempData["Success"] = "Recommendation deleted.";
            }
            return RedirectToAction(nameof(Recommendations));
        }

        public IActionResult Meals()
        {
            var meals = _store.MealPlans.OrderBy(m => m.MealType).ThenBy(m => m.Title).ToList();
            return View(meals);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult SaveMeal(MealPlan model)
        {
            if (!ModelState.IsValid)
            {
                TempData["Error"] = "Please fill in all required meal plan fields.";
                return RedirectToAction(nameof(Meals));
            }

            if (model.Id == 0)
            {
                model.Id = _store.NextMealId();
                _store.MealPlans.Add(model);
                TempData["Success"] = $"Meal suggestion '{model.Title}' added.";
            }
            else
            {
                var existing = _store.MealPlans.FirstOrDefault(m => m.Id == model.Id);
                if (existing != null)
                {
                    existing.Title = model.Title;
                    existing.MealType = model.MealType;
                    existing.AgeGroup = model.AgeGroup;
                    existing.DietType = model.DietType;
                    existing.FoodItemsDescription = model.FoodItemsDescription;
                    existing.NutritionalHighlights = model.NutritionalHighlights;
                    existing.AllergenTags = model.AllergenTags;
                    existing.PrepTips = model.PrepTips;
                    existing.EstimatedCalories = model.EstimatedCalories;
                    existing.IsActive = model.IsActive;
                    TempData["Success"] = $"Meal suggestion '{model.Title}' updated.";
                }
            }

            return RedirectToAction(nameof(Meals));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteMeal(int id)
        {
            var meal = _store.MealPlans.FirstOrDefault(m => m.Id == id);
            if (meal != null)
            {
                _store.MealPlans.Remove(meal);
                TempData["Success"] = $"Meal suggestion '{meal.Title}' deleted.";
            }
            return RedirectToAction(nameof(Meals));
        }
    }
}
