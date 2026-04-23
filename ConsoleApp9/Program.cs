using System;
using System.Collections.Generic;
using System.Linq;

namespace ConsoleApp5
{
    class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    class Customer
    {
        public string CompanyName { get; set; }
        public string Country { get; set; }
    }

    class Order
    {
        public string Country { get; set; }
        public decimal Total { get; set; }
    }

    internal class Program
    {
        static void Main(string[] args)
        {
            
            var products = new List<Product>()
            {
                new Product{ ProductID=1, ProductName="Chai", Category="Beverages", UnitPrice=18, UnitsInStock=39 },
                new Product{ ProductID=2, ProductName="Chang", Category="Beverages", UnitPrice=19, UnitsInStock=17 },
                new Product{ ProductID=3, ProductName="Aniseed Syrup", Category="Condiments", UnitPrice=10, UnitsInStock=13 },
                new Product{ ProductID=4, ProductName="Chef Anton", Category="Condiments", UnitPrice=22, UnitsInStock=0 },
                new Product{ ProductID=5, ProductName="Ikura", Category="Seafood", UnitPrice=31, UnitsInStock=20 },
                new Product{ ProductID=6, ProductName="Konbu", Category="Seafood", UnitPrice=6, UnitsInStock=24 },
                new Product{ ProductID=7, ProductName="Luxury Item", Category="Other", UnitPrice=120, UnitsInStock=5 },
                new Product{ ProductID=18, ProductName="Special Product", Category="Other", UnitPrice=55, UnitsInStock=2 }
            };

            var customers = new List<Customer>()
            {
                new Customer{ CompanyName="ABC", Country="Germany"},
                new Customer{ CompanyName="XYZ", Country="France"},
                new Customer{ CompanyName="LMN", Country="UK"}
            };

            var orders = new List<Order>()
            {
                new Order{ Country="Germany", Total=100},
                new Order{ Country="Germany", Total=200},
                new Order{ Country="France", Total=150}
            };

            // 1
            Console.WriteLine("Q1:");
            var q1 = products.OrderByDescending(p => p.UnitPrice).Take(3);
            foreach (var p in q1) Console.WriteLine(p.ProductName);

            // 2
            Console.WriteLine("\nQ2:");
            var q2 = products.Skip(5).Take(5);
            foreach (var p in q2) Console.WriteLine(p.ProductName);

            // 3
            Console.WriteLine("\nQ3:");
            var q3 = products.OrderBy(p => p.UnitPrice).TakeWhile(p => p.UnitPrice < 25);
            foreach (var p in q3) Console.WriteLine(p.ProductName);

            // 4
            Console.WriteLine("\nQ4:");
            var q4 = products.Where(p => p.Category == "Seafood").All(p => p.UnitsInStock > 0);
            Console.WriteLine(q4);

            // 5
            Console.WriteLine("\nQ5:");
            int[] ids = { 3, 9, 13, 18 };
            Console.WriteLine(ids.Contains(9));

            // 6
            Console.WriteLine("\nQ6:");
            var q6 = products.GroupBy(p => p.Category);
            foreach (var g in q6)
                Console.WriteLine(g.Key + " -> " + g.Count());

            // 7
            Console.WriteLine("\nQ7:");
            var q7 = products.GroupBy(p => p.Category);
            foreach (var g in q7)
                Console.WriteLine(g.Key + ": " + string.Join(", ", g.Select(p => p.ProductName)));

            // 8
            Console.WriteLine("\nQ8:");
            var q8 = products.GroupBy(p => p.Category)
                             .Where(g => g.Count() > 3);
            foreach (var g in q8)
                Console.WriteLine(g.Key);

            // 9 (Query syntax)
            Console.WriteLine("\nQ9:");
            var q9 = from o in orders
                     group o by o.Country into g
                     select new
                     {
                         Country = g.Key,
                         Count = g.Count(),
                         Total = g.Sum(x => x.Total)
                     };

            foreach (var item in q9)
                Console.WriteLine(item.Country + " - " + item.Count + " - " + item.Total);

            // 10
            Console.WriteLine("\nQ10:");
            Console.WriteLine(products.Sum(p => p.UnitsInStock));

            // 11
            Console.WriteLine("\nQ11:");
            Console.WriteLine("Min: " + products.Min(p => p.UnitPrice));
            Console.WriteLine("Max: " + products.Max(p => p.UnitPrice));

            // 12
            Console.WriteLine("\nQ12:");
            var q12 = products.Select(p => p.Category).Distinct();
            foreach (var c in q12) Console.WriteLine(c);

            // 13
            Console.WriteLine("\nQ13:");
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };
            var q13 = setA.Except(setB);
            foreach (var x in q13) Console.WriteLine(x);

            // 14
            Console.WriteLine("\nQ14:");
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            var q14 = list1
                .Where(c => !list2.Any(x => x.ToLower() == c.ToLower()));

            foreach (var c in q14) Console.WriteLine(c);

            // 15
            Console.WriteLine("\nQ15:");
            var dict = products.ToDictionary(p => p.ProductID);
            Console.WriteLine(dict[18].ProductName);

            // 16
            Console.WriteLine("\nQ16:");
            var q16 = products.First(p => p.UnitPrice > 50);
            Console.WriteLine(q16.ProductName);

            // 17
            Console.WriteLine("\nQ17:");
            var q17 = products.FirstOrDefault(p => p.UnitPrice > 500);
            Console.WriteLine(q17 == null ? "null" : q17.ProductName);

            // 18
            Console.WriteLine("\nQ18:");
            var q18 = Enumerable.Range(1, 10).Select(x => 7 * x);
            foreach (var x in q18) Console.Write(x + " ");

            // 19
            Console.WriteLine("\n\nQ19:");
            var q19 = Enumerable.Range(1, 30).Where(x => x % 2 == 0);
            foreach (var x in q19) Console.Write(x + " ");

            // 20
            Console.WriteLine("\n\nQ20:");
            var q20 = products.Take(3).Select(p => p.ProductName)
                .Concat(customers.Take(3).Select(c => c.CompanyName));

            foreach (var x in q20) Console.WriteLine(x);

            // 21
            Console.WriteLine("\nQ21:");
            var q21 = products.Zip(customers,
                (p, c) => p.ProductName + " sold to " + c.CompanyName);

            foreach (var x in q21) Console.WriteLine(x);

            Console.WriteLine("\nDone ✅");
        }
    }
}