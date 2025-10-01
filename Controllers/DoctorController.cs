using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApp.Models;
using TestApp.Services;

namespace TestApp.Controllers
{
    [Authorize]
    public class DoctorController : Controller
    {
        IDoctor _dr;
        ResponseData res = new ResponseData();
        public DoctorController(IDoctor _dr)
        {
            this._dr = _dr;
        }
        public IActionResult Index()
        {
            var vm = new DoctorVM();
            return View(vm);
        }
        [HttpGet]
        public IActionResult GetAllDr(string key = "")
        {
            var allDr = _dr.GetAll();

            var DrList = string.IsNullOrEmpty(key)
                ? allDr.ToList()
                : allDr
                    .Where(w => w.Name != null &&
                                w.Name.ToLower().Contains(key.ToLower()))
                    .ToList();
            res.Code = 0;
            res.Message = DrList;
            return Json(res);
        }

        [HttpGet]
        public IActionResult GetDrById(int id)
        {
            var DR = _dr.GetById(id);
            res.Code = 0;
            res.Message = DR;
            return Json(res);

        }

        [HttpPost]
        public IActionResult save([FromBody] DoctorVM obj)
        {
            bool result = _dr.Save(obj);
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
            bool result = _dr.Delete(id);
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
    }
}
