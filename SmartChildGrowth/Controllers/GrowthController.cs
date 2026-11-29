using System.Security.Claims;
using System.Text.Json;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartChildGrowth.Data;
using SmartChildGrowth.Models;
using SmartChildGrowth.Services;
using SmartChildGrowth.ViewModels;

namespace SmartChildGrowth.Controllers
{
    [Authorize]
    public class GrowthController : Controller
    {
        private readonly InMemoryDataStore _store;
        private readonly WhoGrowthService _whoService;

        public GrowthController(InMemoryDataStore store, WhoGrowthService whoService)
        {
            _store = store;
            _whoService = whoService;
        }

        private string CurrentUserId => User.FindFirstValue(ClaimTypes.NameIdentifier) ?? string.Empty;

        public IActionResult Index(int? childId)
        {
            return View(BuildGrowthViewModel(childId));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AddRecord([Bind(Prefix = "NewRecord")] GrowthRecord record)
        {
            var child = _store.Children.FirstOrDefault(c => c.Id == record.ChildId && c.ParentId == CurrentUserId);
            if (child == null) return NotFound();

            if (record.RecordedDate.Date < child.DateOfBirth.Date)
                ModelState.AddModelError("NewRecord.RecordedDate", "Measurement date cannot be earlier than the child's date of birth.");

            if (!ModelState.IsValid)
            {
                var vm = BuildGrowthViewModel(record.ChildId);
                vm.NewRecord = record;
                return View("Index", vm);
            }

            var eval = _whoService.Evaluate(child, record.HeightCm, record.WeightKg, record.RecordedDate);
            record.Id = _store.NextGrowthId();
            record.Child = child;
            record.Bmi = eval.Bmi;
            record.WhoHeightStatus = eval.WhoHeightStatus;
            record.WhoWeightStatus = eval.WhoWeightStatus;
            record.BmiCategory = eval.BmiCategory;

            var latestExisting = _store.GrowthRecords
                .Where(g => g.ChildId == child.Id)
                .OrderByDescending(g => g.RecordedDate)
                .FirstOrDefault();

            if (latestExisting == null || record.RecordedDate >= latestExisting.RecordedDate)
            {
                child.HeightCm = record.HeightCm;
                child.WeightKg = record.WeightKg;
            }

            _store.GrowthRecords.Add(record);

            TempData["Success"] = $"Growth record saved! Calculated BMI: {eval.Bmi:F1} ({eval.BmiCategory}).";
            return RedirectToAction(nameof(Index), new { childId = child.Id });
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteRecord(int id)
        {
            var record = _store.GrowthRecords
                .FirstOrDefault(g => g.Id == id && _store.Children.Any(c => c.Id == g.ChildId && c.ParentId == CurrentUserId));

            if (record == null) return NotFound();

            int childId = record.ChildId;
            _store.GrowthRecords.Remove(record);

            TempData["Success"] = "Growth measurement record removed.";
            return RedirectToAction(nameof(Index), new { childId });
        }

        private GrowthViewModel BuildGrowthViewModel(int? childId)
        {
            var children = _store.Children
                .Where(c => c.ParentId == CurrentUserId)
                .OrderBy(c => c.FullName)
                .ToList();

            var selected = childId.HasValue
                ? children.FirstOrDefault(c => c.Id == childId.Value)
                : children.FirstOrDefault();

            var vm = new GrowthViewModel
            {
                Children = children,
                SelectedChild = selected
            };

            if (selected != null)
            {
                vm.NewRecord = new GrowthRecord
                {
                    ChildId = selected.Id,
                    RecordedDate = DateTime.Today,
                    HeightCm = selected.HeightCm,
                    WeightKg = selected.WeightKg
                };

                var records = _store.GrowthRecords
                    .Where(g => g.ChildId == selected.Id)
                    .OrderBy(g => g.RecordedDate)
                    .ToList();

                vm.Records = records.OrderByDescending(r => r.RecordedDate).ToList();

                var latest = records.LastOrDefault();
                vm.LatestEvaluation = latest != null
                    ? _whoService.Evaluate(selected, latest.HeightCm, latest.WeightKg, latest.RecordedDate)
                    : _whoService.Evaluate(selected, selected.HeightCm, selected.WeightKg, DateTime.Today);

                var labels = new List<string>();
                var heights = new List<double>();
                var whoHeights = new List<double>();
                var weights = new List<double>();
                var whoWeights = new List<double>();
                var bmis = new List<double>();
                var bmiLows = new List<double>();
                var bmiHighs = new List<double>();

                foreach (var r in records)
                {
                    int ageMonths = _whoService.GetAgeInMonthsAtDate(selected.DateOfBirth, r.RecordedDate);
                    var who = _whoService.GetWhoReference(selected.Gender, ageMonths);
                    labels.Add(r.RecordedDate.ToString("dd MMM yy"));
                    heights.Add(r.HeightCm);
                    whoHeights.Add(who.MedianHeightCm);
                    weights.Add(r.WeightKg);
                    whoWeights.Add(who.MedianWeightKg);
                    bmis.Add(r.Bmi);
                    bmiLows.Add(who.BmiLowHealthy);
                    bmiHighs.Add(who.BmiHighHealthy);
                }

                vm.ChartLabelsJson = JsonSerializer.Serialize(labels);
                vm.ChildHeightJson = JsonSerializer.Serialize(heights);
                vm.WhoMedianHeightJson = JsonSerializer.Serialize(whoHeights);
                vm.ChildWeightJson = JsonSerializer.Serialize(weights);
                vm.WhoMedianWeightJson = JsonSerializer.Serialize(whoWeights);
                vm.ChildBmiJson = JsonSerializer.Serialize(bmis);
                vm.WhoBmiLowJson = JsonSerializer.Serialize(bmiLows);
                vm.WhoBmiHighJson = JsonSerializer.Serialize(bmiHighs);
            }

            return vm;
        }
    }
}
