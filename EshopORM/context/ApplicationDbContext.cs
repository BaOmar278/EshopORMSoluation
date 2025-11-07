using EshopORM.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EshopORM.context
{
    public class ApplicationDbContext : DbContext
    {

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            string con = "Data Source=localhost\\MSSQLSERVER05;Database=EshopORM; Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=True;Application Intent=ReadWrite;Multi Subnet Failover=False";
            optionsBuilder.UseSqlServer(con);
        }

       public DbSet<Category> categories {  get; set; }
        public DbSet<Product> products { get; set; }
        public DbSet<Customer> customers { get; set; }
        public DbSet<Order> orders { get; set; }
        public DbSet<CustomerContact> customersContact { get; set; }
        public DbSet<PaymenInfo> paymenInfo { get; set; }
        public DbSet<OrderItem> ordersItem { get; set; }
        public DbSet<Review> reviews { get; set; }
        public DbSet<ShippingAddress> shippingAddresses { get; set; }

    }
}
