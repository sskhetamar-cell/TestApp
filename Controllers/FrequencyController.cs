using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApp.DBContex;
using TestApp.Models;

namespace TestApp.Controllers
{
    [Authorize]
    public class FrequencyController : Controller
    {
        private readonly ClinicContext _ctx;

        public FrequencyController(ClinicContext ctx)
        {
            _ctx = ctx;
        }

        // GET: Frequency list + create form
        public IActionResult Index()
        {
            var vm = new Frequency
            {
                FrequencyList = _ctx.TblFrequencies.OrderBy(f => f.FrequencyId).ToList()
            };
            return View(vm);
        }

        // POST: Create new frequency
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(Frequency model)
        {
            if (ModelState.IsValid && model.NewFrequency != null)
            {
                model.NewFrequency.FrequencyText = model.NewFrequency.FrequencyText?.Trim();

                _ctx.TblFrequencies.Add(model.NewFrequency);
                _ctx.SaveChanges();
                TempData["SuccessMessage"] = "वारंवारिता यशस्वीरित्या जतन झाली.";
                return RedirectToAction(nameof(Index));
            }

            model.FrequencyList = _ctx.TblFrequencies.OrderBy(f => f.FrequencyId).ToList();
            return View(model);
        }
    }
}
