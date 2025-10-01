using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TestApp.Models;
using TestApp.Services;

namespace TestApp.Controllers
{
    [Authorize]
    public class PatientController : Controller
    {
        IPatient _Pat;
        ResponseData res = new ResponseData();
        public PatientController(IPatient _Pat)
        {
            this._Pat = _Pat;
        }
        public IActionResult Index()
        {
            return View();
        }
        [HttpGet]
        public IActionResult GetAllPat(string key = "")
        {
            var allPat = _Pat.GetAll();

            var PatList = string.IsNullOrEmpty(key)
                ? allPat.ToList()
                : allPat
                    .Where(w => w.Name != null &&
                                w.Name.ToLower().Contains(key.ToLower()))
                    .ToList();
            res.Code = 0;
            res.Message = PatList;
            return Json(res);
        }

        [HttpGet]
        public IActionResult GetPatById(int id)
        {
            var Pat = _Pat.GetById(id);
            res.Code = 0;
            res.Message = Pat;
            return Json(res);

        }

        [HttpPost]
        public IActionResult save([FromBody] PatientVM obj)
        {
            bool result = _Pat.Save(obj);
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
            bool result = _Pat.Delete(id);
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
