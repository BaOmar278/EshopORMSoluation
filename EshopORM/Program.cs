using EshopORM.context;
using EshopORM.Models;

namespace EshopORM
{
    internal class Program
    {
        static void Main(string[] args)
        {


            Console.WriteLine(" Welcome to E-Shop Database Seeder\n");

            using (var context = new ApplicationDbContext())
            {
                var electronics = new Category { Name = "Electronics" };
                var fashion = new Category { Name = "Fashion" };

          
                var phone = new Product
                {
                    Name = "iPhone 16",
                    Description = "Apple smartphone",
                    price = 499.99,
                    Category = electronics
                };

                var shirt = new Product
                {
                    Name = "T-Shirt",
                    Description = "Cotton shirt",
                    price = 19.99,
                    Category = fashion
                };

              
                var customer = new Customer
                {
                    name = "Fatma",
                    email = "fatma@example.com"
                };

       
                var contact = new CustomerContact
                {
                    contactType = "Phone",
                    contactValue = "+96890000000",
                    Customer = customer
                };

                var address = new ShippingAddress
                {
                    street = "123 Main St",
                    city = "Muscat",
                    state = "Muscat",
                    postalCode = "111",
                    country = "Oman",
                    Customer = customer
                };

                var payment = new PaymenInfo
                {
                    paymentMethod = "Credit Card",
                    cardNumber = "1234567890123456",
                    expirationDate = new DateOnly(2030, 12, 31),
                    cvv = 123,
                    Customer = customer
                };

             
                var order = new Order
                {
                    orderDate = DateOnly.FromDateTime(DateTime.Now),
                    totalPrice = 519.98,
                    Customer = customer
                };

               
                var item1 = new OrderItem
                {
                    Order = order,
                    Product = phone,
                    quantity = 1,
                    price = phone.price
                };

                var item2 = new OrderItem
                {
                    Order = order,
                    Product = shirt,
                    quantity = 1,
                    price = shirt.price
                };

     
                context.categories.Add(electronics);
                context.categories.Add(fashion);
                context.products.Add(phone);
                context.products.Add(shirt);
                context.customers.Add(customer);
                context.customersContact.Add(contact);
                context.shippingAddresses.Add(address);
                context.paymenInfo.Add(payment);
                context.orders.Add(order);
                context.ordersItem.Add(item1);
                context.ordersItem.Add(item2);

                context.SaveChanges();

                Console.WriteLine(" Records added successfully!\n");

                // 🖥️ عرض البيانات المدخلة
                Console.WriteLine("Products:");
                Console.WriteLine("----------------------------------------");
                foreach (var p in context.products.ToList())
                {
                    Console.WriteLine($"{p.Id,-3} {p.Name,-15} {p.price,8:C}");
                }

                Console.WriteLine("\nCustomers:");
                Console.WriteLine("----------------------------------------");
                foreach (var c in context.customers.ToList())
                {
                    Console.WriteLine($"{c.Id,-3} {c.name,-15} {c.email}");
                }
            }

            Console.WriteLine("\nDone!");
        }
    }
}