using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartChildGrowth.Data;
using SmartChildGrowth.Services;
using SmartChildGrowth.ViewModels;

namespace SmartChildGrowth.Controllers
{
    [Authorize]
    public class DashboardController : Controller
    {
        private readonly InMemoryDataStore _store;
        private readonly WhoGrowthService _whoService;

        public DashboardController(InMemoryDataStore store, WhoGrowthService whoService)
        {
            _store = store;
            _whoService = whoService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public IActionResult Index(int? childId, string? search)
        {
            var user = _store.Users.FirstOrDefault(u => u.Id == CurrentUserId);
            if (user == null) return Challenge();

            var allChildren = _store.Children
                .Where(c => c.ParentId == user.Id)
                .OrderBy(c => c.FullName)
                .ToList();

            var childIds = allChildren.Select(c => c.Id).ToHashSet();
            var allGrowth = _store.GrowthRecords.Where(g => childIds.Contains(g.ChildId)).ToList();
            var allNutrition = _store.NutritionRecords.Where(n => childIds.Contains(n.ChildId)).ToList();

            var selectedChild = !string.IsNullOrWhiteSpace(search)
                ? allChildren.FirstOrDefault(c => c.FullName.Contains(search.Trim(), StringComparison.OrdinalIgnoreCase)) ?? allChildren.FirstOrDefault()
                : (childId.HasValue ? allChildren.FirstOrDefault(c => c.Id == childId.Value) : allChildren.FirstOrDefault());

            var activities = new List<ActivityItem>();
            foreach (var c in allChildren.OrderByDescending(c => c.CreatedAt).Take(3))
            {
                activities.Add(new ActivityItem
                {
                    Icon = "bi-person-plus-fill",
                    BadgeClass = "badge-soft-lavender",
                    Title = $"Registered {c.FullName}",
                    Subtitle = $"{c.AgeDisplay} • {c.Gender}",
                    Date = c.CreatedAt.ToLocalTime()
                });
            }
            foreach (var g in allGrowth.OrderByDescending(g => g.RecordedDate).Take(4))
            {
                var cName = allChildren.FirstOrDefault(c => c.Id == g.ChildId)?.FullName ?? "Child";
                activities.Add(new ActivityItem
                {
                    Icon = "bi-rulers",
                    BadgeClass = "badge-soft-blue",
                    Title = $"Growth logged for {cName}",
                    Subtitle = $"{g.HeightCm:F1} cm • {g.WeightKg:F1} kg (BMI {g.Bmi:F1})",
                    Date = g.RecordedDate
                });
            }
            foreach (var n in allNutrition.OrderByDescending(n => n.AssessmentDate).Take(3))
            {
                var cName = allChildren.FirstOrDefault(c => c.Id == n.ChildId)?.FullName ?? "Child";
                activities.Add(new ActivityItem
                {
                    Icon = "bi-apple",
                    BadgeClass = "badge-soft-mint",
                    Title = $"Nutrition check for {cName}",
                    Subtitle = $"Wellness Score: {n.NutritionScore}/100 • {n.WaterGlasses} glasses water",
                    Date = n.AssessmentDate
                });
            }

            var orderedActivities = activities.OrderByDescending(a => a.Date).Take(6).ToList();

            var vm = new DashboardViewModel
            {
                ParentName = user.FullName,
                ParentEmail = user.Email,
                Children = allChildren,
                SelectedChild = selectedChild,
                TotalChildrenCount = allChildren.Count,
                TotalGrowthRecordsCount = allGrowth.Count,
                TotalNutritionRecordsCount = allNutrition.Count,
                RecentActivitiesCount = orderedActivities.Count,
                RecentActivities = orderedActivities,
                Recommendations = _store.NutritionRecommendations
                    .Where(r => r.IsActive)
                    .Take(3)
                    .ToList()
            };

            if (selectedChild != null)
            {
                var growthRecords = allGrowth
                    .Where(g => g.ChildId == selectedChild.Id)
                    .OrderBy(g => g.RecordedDate)
                    .ToList();

                vm.LatestGrowth = growthRecords.LastOrDefault();
                if (vm.LatestGrowth != null)
                {
                    vm.LatestGrowthEval = _whoService.Evaluate(
                        selectedChild,
                        vm.LatestGrowth.HeightCm,
                        vm.LatestGrowth.WeightKg,
                        vm.LatestGrowth.RecordedDate);
                }

                vm.LatestNutrition = allNutrition
                    .Where(n => n.ChildId == selectedChild.Id)
                    .OrderByDescending(n => n.AssessmentDate)
                    .FirstOrDefault();

                var ageGroup = selectedChild.AgeGroupLabel;
                vm.Recommendations = _store.NutritionRecommendations
                    .Where(r => r.IsActive && (r.AgeGroup == "All" || r.AgeGroup == ageGroup))
                    .Take(3)
                    .ToList();

                var labels = growthRecords.Select(r => r.RecordedDate.ToString("dd MMM yyyy")).ToList();
                var heights = growthRecords.Select(r => r.HeightCm).ToList();
                var weights = growthRecords.Select(r => r.WeightKg).ToList();
                var whoHeights = growthRecords.Select(r =>
                    _whoService.GetWhoReference(selectedChild.Gender, _whoService.GetAgeInMonthsAtDate(selectedChild.DateOfBirth, r.RecordedDate)).MedianHeightCm).ToList();
                var whoWeights = growthRecords.Select(r =>
                    _whoService.GetWhoReference(selectedChild.Gender, _whoService.GetAgeInMonthsAtDate(selectedChild.DateOfBirth, r.RecordedDate)).MedianWeightKg).ToList();

                vm.ChartLabelsJson = JsonSerializer.Serialize(labels);
                vm.ChildHeightJson = JsonSerializer.Serialize(heights);
                vm.WhoHeightJson = JsonSerializer.Serialize(whoHeights);
                vm.ChildWeightJson = JsonSerializer.Serialize(weights);
                vm.WhoWeightJson = JsonSerializer.Serialize(whoWeights);
            }

            return View(vm);
        }

        [HttpGet]
        public IActionResult Settings()
        {
            var user = _store.Users.FirstOrDefault(u => u.Id == CurrentUserId);
            if (user == null) return Challenge();
            return View(user);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Settings(string fullName)
        {
            var user = _store.Users.FirstOrDefault(u => u.Id == CurrentUserId);
            if (user == null) return Challenge();

            if (!string.IsNullOrWhiteSpace(fullName) && fullName.Trim().Length >= 2)
            {
                user.FullName = fullName.Trim();
                TempData["Success"] = "Account profile settings updated.";
            }
            else
            {
                TempData["Error"] = "Please enter a valid full name (at least 2 characters).";
            }

            return RedirectToAction(nameof(Settings));
        }
    }
}
