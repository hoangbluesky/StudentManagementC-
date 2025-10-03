using Microsoft.AspNetCore.Mvc;

namespace StudentManagement.Controllers
{
    public class AuthController: Controller
    {
        [Route("login")]  // => URL /Login
        [HttpGet]
        public IActionResult Login()
        {
            return View(); 
        }
        [Route("register")]
        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Login(string email, string password)
        {
            if (email == "admin@gmail.com" && password == "123")
            {
                return RedirectToAction("HomePage","Home");

            }
            return View();
        }
    }
}
