using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Diagnostics;
using System.Security.Claims;
using TestApp.DBContex;
using TestApp.Models;

namespace TestApp.Controllers
{
    public class HomeController : Controller
    {
        IConfiguration conf;
        ClinicContext ctx;

        public HomeController(IConfiguration _conf, ClinicContext ctx)
        {
            conf = _conf;
            this.ctx = ctx;

        }

        public IActionResult Index()
        {
            string str = conf.GetConnectionString("DbConnection");

            string AppName = conf.GetValue<string>("AppName");

            return View();
        }
        [HttpGet]
        public IActionResult Login()
        {
            return View();
        }
        public IActionResult Login(LoginVM obj)
        {
            if (!ModelState.IsValid)
            {
                return View(obj);
            }

            var doctor = ctx.TblDoctors
                .FirstOrDefault(d => d.Email == obj.Username && d.Password == obj.Password);

            if (doctor != null)
            {
                var claims = new List<Claim>
                    {
                        new Claim(ClaimTypes.Email, obj.Username),
                        new Claim("Password", obj.Password ?? string.Empty),
                        new Claim("DrName", doctor.Name ?? string.Empty),
                        new Claim("Login",DateTime.Now.ToString())

                    };
                var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
                var claimsPrincipal = new ClaimsPrincipal(claimsIdentity);
                HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, claimsPrincipal);

                return RedirectToAction("Create", "Prescription");
            }

            ModelState.AddModelError("", "Invalid Username or Password");
            return View(obj);
        }
        public IActionResult Logout()
        {
            HttpContext.SignOutAsync();
            return RedirectToAction("Login", "Home");
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
