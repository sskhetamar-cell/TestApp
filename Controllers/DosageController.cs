using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TestApp.DBContex;
using TestApp.Models;

namespace TestApp.Controllers
{
    [Authorize]
    public class DosageController : Controller
    {
        ClinicContext ctx;
        public DosageController(ClinicContext ctx)
        {
            this.ctx = ctx;
        }
        public IActionResult Index()
        {
            var vm = new DosageViewModel
            {
                DosageList = ctx.TblDosages.ToList()
            };
            return View(vm);
        }
        [HttpPost]
        public IActionResult Index(DosageViewModel model)
        {
            if (ModelState.IsValid && model.NewDosage != null)
            {
                ctx.TblDosages.Add(model.NewDosage);
                ctx.SaveChanges();
                return RedirectToAction("Index");
            }

            // Reload the list if invalid
            model.DosageList = ctx.TblDosages.ToList();
            return View(model);
        }
    }
}


