using Microsoft.AspNetCore.Mvc;
using StronglyTypedDemo.Models;

namespace StronglyTypedDemo.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            Login login = new Login() { UserName="admin",Password="pass@123"};
            return View(login);
        }
        public IActionResult Login(Login login)
        {
            if (login.UserName == "admin" && login.Password == "pass#123")
            {
                ViewBag.Message = "Valid User";
            }
            else
            {
                ViewBag.Message = "Invalid User";
            }
                return View();
        }
    }
}
