using System.ComponentModel.DataAnnotations;

namespace MVCShop.Models
{
    public class UserMVC
    {
        [Key]
        public String EmailId { get; set; }
        public String Name { get; set; }
        public String Password { get; set; }
    }
}
