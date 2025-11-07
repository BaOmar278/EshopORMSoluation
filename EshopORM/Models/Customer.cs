using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopORM.Models
{
    public class Customer
    {
        public int Id { get; set; }
        public string name { get; set; }
        public string email { get; set; }

        public ICollection<ShippingAddress> shippingAddresses { get; set; } = new HashSet<ShippingAddress>();
        public ICollection<Review> Reviews { get; set; } = new HashSet<Review>();

        public CustomerContact CustomerContact { get; set; }

        public ICollection<Order> Orders { get; set; } = new HashSet<Order>();
        public ICollection<PaymenInfo> PaymenInfos { get; set; }= new HashSet<PaymenInfo>();
    }

}