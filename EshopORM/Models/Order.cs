using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopORM.Models
{
    public class Order
    {
        public int Id { get; set; }
        public DateOnly orderDate { get; set; }
        public double totalPrice { get; set; }

        [ForeignKey(nameof(Customer))]
        public int customerId { get; set; }
        public Customer Customer { get; set; }

        public ICollection<OrderItem> orderItems { get; set; } = new HashSet<OrderItem>();
    }
}
