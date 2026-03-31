using efproject.Data;
using efproject.Models;
using Microsoft.EntityFrameworkCore;

namespace efproject
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var context = new ApplicationDbContext();
            //1-List all customers' first and last names along with their email addresses

            var customerNames = context.Customers.Select(e => new
            {
                e.FirstName,
                e.LastName,
                e.Email
            });
    

            foreach (var item in customerNames)
            {
                Console.WriteLine($" Customer Name :{item.FirstName} {item.LastName} - Customer Email :{item.Email}");
            }


            //-2Retrieve all orders processed by a specific staff member (e.g., staff_id = 3)
            var orders = context.Orders.Where(e => e.StaffId == 3);
            foreach (var item in orders)
            {
                Console.WriteLine($" Order ID:{item.OrderId}");
            }

            //3-Get all products that belong to a category named "Mountain Bikes".

            var result = context.Products.Join(
                context.Categories,
                p => p.CategoryId,
                c => c.CategoryId,
                (p, c) => new
                {

                  ProductName = p.ProductName,
                  CategoryName = c.CategoryName
                }).Where(x => x.CategoryName == "Mountain Bikes");
            //var result = context.Products.Include(p => p.Category).Where(p => p.Category.CategoryName == "Mountain Bikes");

            foreach (var item in result)
            {
                Console.WriteLine(item.ProductName);
            }

            //4--Count the total number of orders per store.
            var noorders = context.Orders.GroupBy(e => e.StoreId)
                .Select(e => new
                {
                    StoreId = e.Key,
                    Count = e.Count()
                });
            foreach (var item in noorders)
            {
                Console.WriteLine($"Store ID:{item.StoreId} - Number of orders: {item.Count}");
            }

            //5- List all orders that have not been shipped yet (shipped_date is null).

            var nonShippedOrders = context.Orders.Where(e => e.ShippedDate == null);
            foreach (var item in nonShippedOrders)
            {
                Console.WriteLine(item.OrderId);
            }

            //6- Display each customer’s full name and the number of orders they have placed.
            var NamesAndOrders = context.Customers
                .Include(e => e.Orders)
                .Select(e => new
                {
                    Name = e.FirstName + " " + e.LastName,
                    Count = e.Orders.Count()
                });
            foreach (var item in NamesAndOrders)
            {
                Console.WriteLine($"Customer full name:{item.Name} - Orders: {item.Count}");
            }

            //7.- List all products that have never been ordered (not found in order_items)
            var nonOrderedProducts = context.Products
                .Where(p => !p.OrderItems.Any());


            foreach (var item in result)
            {
                Console.WriteLine($"nonOrderedProducts{item.ProductName}");
            }

            //8.Display products that have a quantity of less than 5 in any store stock
            var Under5QuantityProducts = context.Stocks
                 .Where(e => e.Quantity < 5)
                 .Select(e => e.Product);

            foreach (var item in Under5QuantityProducts)
            {
                Console.WriteLine($"product Name:{item.ProductName}");
            }

            //9.- Retrieve the first product from the products table.
            var p1 = context.Products.FirstOrDefault();

            Console.WriteLine($"first product: {p1?.ProductName}");

            //10.Retrieve all products from the products table with a certain model year.
            var productwithmodelyear = context.Products
                .Where(p => p.ModelYear == 2020);


            foreach (var item in productwithmodelyear)
            {
                Console.WriteLine($"products with model year(2020): {item.ProductName}");
            }

            //11.Display each product with the number of times it was ordered.
            var noTimeProductwasorder = context.Products
                .Include(e => e.OrderItems)
                .Select(e => new
                {
                    e.ProductName,
                    Count = e.OrderItems.Count()
                });
             
            foreach (var item in noTimeProductwasorder)
            {
                Console.WriteLine($"product Name: {item.ProductName} - number of times was ordered: {item.Count}");

            }

            //12.Count the number of products in a specific category(1)
            var count = context.Products.Count(e => e.CategoryId == 1);
            Console.WriteLine($"Numder of products in category 1: {count}");


            //13.Calculate the average list price of products.
            var avg = context.Products.Average(e => e.ListPrice);
            Console.WriteLine($"Average of products price: {avg}");

            //14.Retrieve a specific product from the products table by ID
            var product = context.Products.FirstOrDefault(p => p.ProductId == 1);
            Console.WriteLine(product?.ProductName);

            //15- List all products that were ordered with a quantity greater than 3 in any order.
            var productQyantitygreater3 = context.Products
                 .Join(
                context.OrderItems,
                p => p.ProductId,
                o => o.ProductId,
                (p, o) => new
                {
                    p,
                    o
                }).Where(e => e.o.Quantity > 3)
                .Select(e => e.p)
                .Distinct();
            foreach (var item in productQyantitygreater3)
            {
                Console.WriteLine(item.ProductName);
            }

            //16- Display each staff member’s name and how many orders they processed
            var StaffAndorderCount = context.Staffs
                .Include(e => e.Orders)
                .Select(e => new
                {
                    Name = e.FirstName + " " + e.LastName,
                    Count = e.Orders.Count()
                });
 
            foreach (var item in StaffAndorderCount)
            {
                Console.WriteLine($"staff name:{item.Name} -orders number: {item.Count}");
            }


            //17- List active staff members only (active = true) along with their phone numbers
            var ActiveStaff = context.Staffs
                .Where(e => e.Active==1)
                .Select(e => new
                {
                    e.FirstName,
                    e.Phone
                });



            foreach (var item in ActiveStaff)
            {
                Console.WriteLine($"Name of active staff:{item.FirstName} - phone:{item.Phone}");
            }

            //18- List all products with their brand name and category name.
            var ProductAndBrandANDCategory = context.Products
                .Include(e => e.Brand)
                .Include(e => e.Category)
                .Select(e => new
                {
                    e.ProductName,
                    Brand = e.Brand!.BrandName,
                    Category = e.Category!.CategoryName
                });
            foreach (var item in ProductAndBrandANDCategory)
            {
                Console.WriteLine($"product name:{item.ProductName} - brand name:{item.Brand} - category name:{item.Category}");
            }

            //19Retrieve orders that are completed.
            var CompletedOreders = context.Orders
                .Where(o => o.OrderStatus == 4);


            foreach (var item in CompletedOreders)
            {
                Console.WriteLine(item.OrderId);
            }

            //20List each product with the total quantity sold (sum of quantity from order_items)
            var TotalSoldPerProduct = context.OrderItems
                .GroupBy(o => o.ProductId)
                .Select(e => new
                {
                    ProductId = e.Key,
                    Total = e.Sum(e => e.Quantity)
                });
            foreach (var item in TotalSoldPerProduct)
            {
                Console.WriteLine($"{item.ProductId} - {item.Total}");
            }
 
        }
    }
}
