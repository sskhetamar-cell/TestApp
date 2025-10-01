using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using TestApp.DBContex;

namespace TestApp.Controllers
{
    [Authorize]
    public class CategoryController : Controller
    {
        private readonly ClinicContext _context;

        public CategoryController(ClinicContext context)
        {
            _context = context;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetAll()
        {
            var data = _context.TblCategories.ToList();

            // Return as JSON while preserving property names (TypeId, Name, etc.)
            return Json(data, new JsonSerializerOptions
            {
                PropertyNamingPolicy = null
            });
        }

        //Optional: Add Create POST API if you want to handle AJAX create too
        [HttpPost]
        public IActionResult CreateCat([FromBody] TblCategory model)
        {
            if (ModelState.IsValid)
            {
                _context.TblCategories.Add(model);
                _context.SaveChanges();
                return Ok(new { message = "Saved successfully" });
            }
            return BadRequest(ModelState);
        }
    }
}
