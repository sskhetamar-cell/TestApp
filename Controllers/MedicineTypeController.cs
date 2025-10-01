using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
//using TestApp.DbContex;
using TestApp.DBContex;

namespace TestApp.Controllers
{
    [Authorize]
    public class MedicineTypeController : Controller
    {
        private readonly ClinicContext _context;

        public MedicineTypeController(ClinicContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            // Initially loads an empty view (we will fill it with AJAX)
            return View();
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.TblMedicineTypes.ToList();

            // Return as JSON while preserving property names (TypeId, Name, etc.)
            return Json(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            });
        }

        //Optional: Add Create POST API if you want to handle AJAX create too
        [HttpPost]
        public IActionResult Create([FromBody] TblMedicineType model)
        {
            if (ModelState.IsValid)
            {
                _context.TblMedicineTypes.Add(model);
                _context.SaveChanges();
                return Ok(new { message = "Saved successfully" });
            }
            return BadRequest(ModelState);
        }

    }
}
