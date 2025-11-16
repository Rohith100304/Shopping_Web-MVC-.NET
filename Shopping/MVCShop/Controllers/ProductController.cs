using Microsoft.AspNetCore.Mvc;
using Shopping.Repositaries;

namespace MVCShop.Controllers
{
    public class ProductController : Controller
    {
        private  IShop shop;
        public ProductController (IShop shop)
        {
            this.shop = shop;
        }
        public IActionResult Index()
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            List<Shopping.Model.Product> p= shop.GetAllProducts();
            List<MVCShop.Models.ProductMVC> mvcp = new List<Models.ProductMVC>();
            foreach (var product in p)
            {
                MVCShop.Models.ProductMVC tp= new Models.ProductMVC();
                
                tp.Id = product.Id;
                tp.Name = product.Name;
                tp.Price = product.Price;
                mvcp.Add(tp);
            }

            return View(mvcp);
        }

        public IActionResult UserIndex()
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("UserLogin", "User");
            }
            List<Shopping.Model.Product> p = shop.GetAllProducts();
            List<MVCShop.Models.ProductMVC> mvcp = new List<Models.ProductMVC>();
            foreach (var product in p)
            {
                MVCShop.Models.ProductMVC tp = new Models.ProductMVC();

                tp.Id = product.Id;
                tp.Name = product.Name;
                tp.Price = product.Price;
                mvcp.Add(tp);
            }

            return View(mvcp);
        }

        [HttpGet]
        public IActionResult Create()
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Admin");  //session expired/fail
            }
            return View();
        }
        [HttpPost]
        public IActionResult Create(MVCShop.Models.ProductMVC product)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Admin");  //session expired/fail
            }
            if (ModelState.IsValid)
            {
                Shopping.Model.Product p = new Shopping.Model.Product();
                p.Id = product.Id;
                p.Name= product.Name;
                p.Price= product.Price;
                bool r = shop.AddProduct(p);
            }
            return RedirectToAction("Index", "Product");
        }
        
        [HttpGet]
        public IActionResult Edit(int id)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Admin");  //session expired/fail
            }
            
            Shopping.Model.Product p=shop.GetProductById(id);
            MVCShop.Models.ProductMVC mvcp=new Models.ProductMVC();
            mvcp.Id = p.Id;
            mvcp.Name = p.Name;
            mvcp.Price = p.Price;
            return View(mvcp);
        }
        [HttpPost]
        public IActionResult Edit(MVCShop.Models.ProductMVC mvcp)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Admin");  //session expired/fail
            }
            if (ModelState.IsValid)
            {
                Shopping.Model.Product p = new Shopping.Model.Product();
                p.Id = mvcp.Id;
                p.Name = mvcp.Name;
                p.Price = mvcp.Price;
                bool r = shop.UpdateProduct(p);
            }
            return RedirectToAction("Index", "Product");
        }
        [HttpGet]
        public IActionResult Delete(int id)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            Shopping.Model.Product p=shop.GetProductById(id);
            MVCShop.Models.ProductMVC mvcp = new Models.ProductMVC();
            mvcp.Id = p.Id;
            mvcp.Name = p.Name;
            mvcp.Price = p.Price;
            return View(mvcp);
        }
        [HttpPost]
        [ActionName(name:"Delete")]
        public IActionResult Remove(int id)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            shop.RemoveProduct(id);
            return RedirectToAction("Index", "Product");
        }
        [HttpGet]
        public IActionResult Details(int id)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            Shopping.Model.Product p = shop.GetProductById(id);
            MVCShop.Models.ProductMVC mvcp = new Models.ProductMVC();
            mvcp.Id = p.Id;
            mvcp.Name = p.Name;
            mvcp.Price = p.Price;
            return View(mvcp);
        }
        [HttpPost]
        public IActionResult Details(MVCShop.Models.ProductMVC mvcp)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("Index", "Admin");
            }
            if (ModelState.IsValid)
            {
                Shopping.Model.Product p = new Shopping.Model.Product();
                p.Id = mvcp.Id;
                p.Name = mvcp.Name;
                p.Price = mvcp.Price;

                bool r = shop.UpdateProduct(p);
            }
            return RedirectToAction("Index", "Product");
        }

        public IActionResult UDetails(int id)
        {
            if (HttpContext.Session.GetString("email") == null)
            {
                return RedirectToAction("UserIndex", "User");
            }
            Shopping.Model.Product p = shop.GetProductById(id);
            MVCShop.Models.ProductMVC mvcp = new Models.ProductMVC();
            mvcp.Id = p.Id;
            mvcp.Name = p.Name;
            mvcp.Price = p.Price;
            return View(mvcp);
        }

    }

    
}
