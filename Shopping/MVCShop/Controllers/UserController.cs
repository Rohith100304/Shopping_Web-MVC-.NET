using Microsoft.AspNetCore.Mvc;
using Shopping.Repositaries;

namespace MVCShop.Controllers
{
    public class UserController : Controller
    {
        private readonly IShop shop;
        public UserController(IShop shop)
        {
            this.shop = shop;
        }
        [HttpGet]
        public IActionResult UserLogin()
        {
            return View();
        }
        [HttpPost]
        public IActionResult UserLogin(string EmailId, string Password)
        {
            Shopping.Model.User u = shop.ValidateUser(EmailId, Password);
            if (u != null)
            {
                HttpContext.Session.SetString("email", EmailId);
                return RedirectToAction("UserIndex","Product");
            }
            else
            {
                ViewBag.er = "Login Failed/Account not found";
                return View();
            }
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(MVCShop.Models.UserMVC mvcu)
        {
            if (ModelState.IsValid)
            {
                Shopping.Model.User u = new Shopping.Model.User();
                u.EmailId = mvcu.EmailId;
                u.Name = mvcu.Name;
                u.Password = mvcu.Password;
                bool result = shop.AddUser(u);
            }
            return RedirectToAction("UserLogin", "User");
        }
    }
}
