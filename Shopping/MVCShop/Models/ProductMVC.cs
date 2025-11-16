using System.ComponentModel.DataAnnotations;

namespace MVCShop.Models
{
    public class ProductMVC
    {
        [Key]
        public int Id { get; set; }
        public string Name { get; set; }
        public int Price { get; set; }
        
    }
}
