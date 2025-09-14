using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Models
{
    public class ProductType : BaseEntity
    {
        public string Name { get; set; }
        //public ICollection<Product> Products { get; set; } // bussinese use I dont need to use it but if i want to get all products of specific type i can use it so i can remove it if i want
    }
}
