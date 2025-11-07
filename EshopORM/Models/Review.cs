using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopORM.Models
{
    public class Review
    {
        public int Id { get; set; }
        public int rating { get; set; }
        public string comment { get; set; }

        [ForeignKey(nameof(Customer))]
        public int customerId { get; set; }
        public Customer Customer { get; set; }

        [ForeignKey(nameof(Product))]
        public int productId { get; set; }
        public Product Product { get; set; }


    }
}
