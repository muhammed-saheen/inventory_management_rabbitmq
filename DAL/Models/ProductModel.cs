using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Models
{
    public class ProductModel
    {
        public Guid Id { get; set; }
        public string product_name { get; set; }
        public int stock { get; set; }
    }
}
