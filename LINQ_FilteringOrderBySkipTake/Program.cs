using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LINQ_FilteringOrderBySkipTake
{
    class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public double Price { get; set; }
    }
    internal class Program
    {
        // This program demonstrates the use of LINQ methods such as Where, OrderBy, Skip, and Take.
        static void Main(string[] args)
        {
            // Sample Data
            List<Product> products = new List<Product>
        {
            new Product { Id = 1, Name = "Mouse", Price = 500 },
            new Product { Id = 2, Name = "Keyboard", Price = 1200 },
            new Product { Id = 3, Name = "Monitor", Price = 8000 },
            new Product { Id = 4, Name = "USB Cable", Price = 300 },
            new Product { Id = 5, Name = "Laptop", Price = 55000 },
            new Product { Id = 6, Name = "Headphones", Price = 1500 },
            new Product { Id = 7, Name = "Webcam", Price = 2500 },
            new Product { Id = 8, Name = "Pen Drive", Price = 700 }
        };

            // Filtering — products priced above ₹1000
            var filtered = products.Where(p => p.Price > 1000);

            // Sorting — order by Price (ascending)
           var sorted = filtered.OrderBy(p => p.Price);

            // Pagination — get 2 records after skipping the first 2
            var paginated = sorted.Skip(2).Take(2);

            // Display the final result
            Console.WriteLine("Filtered, Sorted, and Paginated Products:\n");
            
            
            foreach (var p in paginated) 
            {
                Console.WriteLine($"{p.Id} \t {p.Name} \t {p.Price}");
            }
        }
    }
}
