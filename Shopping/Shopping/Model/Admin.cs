using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shopping.Model
{
    public class Admin
    {
        [Key]
        public String EmailId { get; set; }
        public String Name { get; set; }
        public String Password { get; set; }
    }
}
