using Shopping.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Repositaries
{
    public class Shop : IShop
    {
        public ShopContext Context { get; set; }
        public Shop() 
        {
            Context = new ShopContext();
        }
        public bool AddAdmin(Admin a)
        {
            try
            {
                Context.Admins.Add(a);
                Context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool AddProduct(Product p)
        {
            try
            {
                Context.Products.Add(p);
                Context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool AddUser(User u)
        {
            try
            {
                Context.Users.Add(u);
                Context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }


        public Product GetProductById(int id)
        {
            try
            {
                return Context.Products.Find(id);
            }
            catch
            {
                return null;
            }
        }

        public List<Product> GetAllProducts()
        {
            try
            {
                return Context.Products.ToList();
            }
            catch
            {
                return null;
            }
        }

        public bool RemoveProduct(int Id)
        {
            try
            {
                Context.Products.Remove(GetProductById(Id));
                Context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public bool UpdateProduct(Product p)
        {
            try
            {
                Product op = Context.Products.Find(p.Id);
                op.Price = p.Price;
                op.Name = p.Name;
                Context.SaveChanges();
                return true;
            }
            catch
            {
                return false;
            }
        }

        public Admin ValidateAdmin(string email, string password)
        {
            try
            {
                Admin admin = Context.Admins.Where(A => A.EmailId == email && A.Password == password).SingleOrDefault();
                return admin;
            }
            catch
            {
                return null;
            }
        }

        public User ValidateUser(string email, string password)
        {
            try
            {
                User user = Context.Users.Where(u => u.EmailId == email && u.Password == password).SingleOrDefault();
                return user;
            }
            catch
            {
                return null;
            }
        }
    }
}
