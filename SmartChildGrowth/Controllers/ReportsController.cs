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
    public class ReportsController : Controller
    {
        private readonly InMemoryDataStore _store;
        private readonly WhoGrowthService _whoService;

        public ReportsController(InMemoryDataStore store, WhoGrowthService whoService)
        {
            _store = store;
            _whoService = whoService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public IActionResult Index(int? childId, DateTime? fromDate, DateTime? toDate)
        {
            var children = _store.Children
                .Where(c => c.ParentId == CurrentUserId)
                .OrderBy(c => c.FullName)
                .ToList();

            var selected = childId.HasValue
                ? children.FirstOrDefault(c => c.Id == childId.Value)
                : children.FirstOrDefault();

            var vm = new ReportViewModel
            {
                Children = children,
                SelectedChild = selected,
                GeneratedOn = DateTime.Now
            };

            if (selected != null)
            {
                var growthQuery = _store.GrowthRecords.Where(g => g.ChildId == selected.Id);
                var nutritionQuery = _store.NutritionRecords.Where(n => n.ChildId == selected.Id);

                if (fromDate.HasValue)
                {
                    growthQuery = growthQuery.Where(g => g.RecordedDate >= fromDate.Value);
                    nutritionQuery = nutritionQuery.Where(n => n.AssessmentDate >= fromDate.Value);
                }

                if (toDate.HasValue)
                {
                    growthQuery = growthQuery.Where(g => g.RecordedDate <= toDate.Value);
                    nutritionQuery = nutritionQuery.Where(n => n.AssessmentDate <= toDate.Value);
                }

                var orderedGrowth = growthQuery.OrderBy(g => g.RecordedDate).ToList();
                vm.GrowthRecords = orderedGrowth.OrderByDescending(g => g.RecordedDate).ToList();
                vm.NutritionRecords = nutritionQuery.OrderByDescending(n => n.AssessmentDate).ToList();

                var latest = orderedGrowth.LastOrDefault();
                if (latest != null)
                    vm.LatestEvaluation = _whoService.Evaluate(selected, latest.HeightCm, latest.WeightKg, latest.RecordedDate);

                vm.ChartLabelsJson = JsonSerializer.Serialize(orderedGrowth.Select(g => g.RecordedDate.ToString("dd MMM yyyy")));
                vm.ChildHeightJson = JsonSerializer.Serialize(orderedGrowth.Select(g => g.HeightCm));
                vm.ChildWeightJson = JsonSerializer.Serialize(orderedGrowth.Select(g => g.WeightKg));
                vm.ChildBmiJson = JsonSerializer.Serialize(orderedGrowth.Select(g => g.Bmi));
            }

            ViewBag.FromDate = fromDate?.ToString("yyyy-MM-dd");
            ViewBag.ToDate = toDate?.ToString("yyyy-MM-dd");
            return View(vm);
        }
    }
}
