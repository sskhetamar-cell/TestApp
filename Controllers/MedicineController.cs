using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
//using TestApp.DbContex;
using TestApp.Models;
using TestApp.Services;

namespace TestApp.Controllers
{
    [Authorize]
    public class MedicineController : Controller
    {
        IMedicine _med;
        ResponseData res = new ResponseData();
        public MedicineController(IMedicine _med)
        {
            this._med = _med;
        }
        public IActionResult Index()
        {
            var vm = new MedicineVM();



            return View(vm);
        }

        [HttpGet]
        public IActionResult GetAllMedicine(string key = "")
        {
            var allMeds = _med.GetAll();

            var MedList = string.IsNullOrEmpty(key)
                ? allMeds.ToList()
                : allMeds
                    .Where(w => w.MedicineName != null &&
                                w.MedicineName.ToLower().Contains(key.ToLower()))
                    .ToList();
            res.Code = 0;
            res.Message = MedList;
            return Json(res);
        }

        [HttpGet]
        public IActionResult GetMedicineById(int id)
        {
            var Med = _med.GetById(id);
            res.Code = 0;
            res.Message = Med;
            return Json(res);

        }

        [HttpPost]
        public IActionResult save([FromBody] MedicineVM obj)
        {
            bool result = _med.Save(obj);
            if (result == true)
            {
                res.Code = 0;
                res.Message = "Saved successfully";
                return Json(res);
            }
            else
            {
                res.Code = -1;
                res.Message = "Unable to Save";
                return Json(res);

            }

        }
        [HttpGet]
        public ActionResult DeleteById(int id)
        {
            bool result = _med.Delete(id);
            if (result == true)
            {
                res.Code = 0;
                res.Message = "Deleted successfully";
                return Json(res);

            }
            else
            {
                res.Code = -1;
                res.Message = "Unable to Delete";
                return Json(res);

            }

        }

        // ✅ This will load Medicine Types for dropdowns
        [HttpGet]
        public IActionResult GetAllTypes()
        {
            var list = _med.GetAllTypes(); // returns List<MedicineType>
            res.Code = 0;
            res.Message = list;
            return Json(res);
        }

        // ✅ This will load Categories for dropdowns
        [HttpGet]
        public IActionResult GetAllCategories()
        {
            var list = _med.GetAllCategories(); // returns List<Category>
            res.Code = 0;
            res.Message = list;
            return Json(res);
        }



    }
}
