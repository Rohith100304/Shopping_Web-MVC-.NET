using Microsoft.AspNetCore.Mvc;
using Shopping.Repositaries;

namespace MVCShop.Controllers
{
    public class AdminController : Controller
    {
        private readonly IShop shop;
        public AdminController(IShop shop)
        {
            this.shop = shop;
        }
        [HttpGet]
        public IActionResult Index()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Index(string EmailId, string Password)
        {
            Shopping.Model.Admin a = shop.ValidateAdmin(EmailId, Password);
            if (a != null)
            {
                HttpContext.Session.SetString("email", EmailId);
                return RedirectToAction("Index","Product");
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
        public IActionResult Create(MVCShop.Models.AdminMVC mvca)
        {
            if (ModelState.IsValid)
            {
                Shopping.Model.Admin a=new Shopping.Model.Admin();
                a.EmailId = mvca.EmailId;
                a.Name=mvca.Name;
                a.Password = mvca.Password;
                bool result=shop.AddAdmin(a);
            }
            return RedirectToAction("Index", "Admin");
        }
    }
}
