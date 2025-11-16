using Shopping.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Repositaries
{
    public interface IShop
    {
        public bool AddProduct(Product p);
        public bool RemoveProduct(int Id);
        public bool UpdateProduct(Product p);
        public List<Product> GetAllProducts();
        public Product GetProductById(int id);

        public User ValidateUser(String email, String password);
        public Admin ValidateAdmin(String email,String password);
        public bool AddAdmin(Admin a);
        public bool AddUser(User u);
    }
}
