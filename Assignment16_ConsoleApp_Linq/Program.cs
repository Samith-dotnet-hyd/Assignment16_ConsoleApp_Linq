using System;
using System.Collections.Generic;
using System.Linq;

namespace LinqAggregationQuerying
{
    class Person
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public string Email { get; set; }
    }

    class Order
    {
        public int OrderId { get; set; }
        public int PersonId { get; set; }
        public int Amount { get; set; }
        public DateTime OrderDate { get; set; }
    }

    class Program
    {
        static void Main(string[] args)
        {
            
            var people = new List<Person>
            {
                new Person { Id = 1, Name = "Alice", Age = 30, Email = "alice@example.com" },
                new Person { Id = 2, Name = "Bob", Age = 25, Email = "" },
                new Person { Id = 3, Name = "Charlie", Age = 35, Email = "charlie@example.com" },
                new Person { Id = 4, Name = "Diana", Age = 40, Email = "diana@example.com" }
            };

            var orders = new List<Order>
            {
                new Order { OrderId = 1, PersonId = 1, Amount = 100, OrderDate = new DateTime(2025, 1, 15) },
                new Order { OrderId = 2, PersonId = 1, Amount = 50,  OrderDate = new DateTime(2025, 2, 20) },
                new Order { OrderId = 3, PersonId = 2, Amount = 75,  OrderDate = new DateTime(2025, 3, 5) },
                new Order { OrderId = 4, PersonId = 3, Amount = 120, OrderDate = new DateTime(2025, 3, 15) },
                new Order { OrderId = 5, PersonId = 4, Amount = 200, OrderDate = new DateTime(2025, 4, 10) }
            };

            
            Console.WriteLine(" Aggregation Operations ");
            var orderSummary = people.Select(p => new
            {
                p.Name,
                TotalOrders = orders.Count(o => o.PersonId == p.Id),
                TotalAmount = orders.Where(o => o.PersonId == p.Id).Sum(o => o.Amount)
            });

            foreach (var item in orderSummary)
                Console.WriteLine($"{item.Name} - Orders: {item.TotalOrders}, Total: {item.TotalAmount}");

            var avgOver30 = orders
                .Where(o => people.First(p => p.Id == o.PersonId).Age > 30)
                .Average(o => o.Amount);

            Console.WriteLine($"Average Order Amount for Age > 30: {avgOver30}");

            var stats = people.Select(p => new
            {
                p.Name,
                Min = orders.Where(o => o.PersonId == p.Id).Min(o => o.Amount),
                Max = orders.Where(o => o.PersonId == p.Id).Max(o => o.Amount),
                Avg = orders.Where(o => o.PersonId == p.Id).Average(o => o.Amount)
            });

            foreach (var s in stats)
                Console.WriteLine($"{s.Name} - Min: {s.Min}, Max: {s.Max}, Avg: {s.Avg:F2}");

            Console.WriteLine("\n Element Operators ");
            var orderOnDate = orders.SingleOrDefault(o => o.OrderDate == new DateTime(2025, 3, 5));
            Console.WriteLine(orderOnDate != null ? $"Order on 2025-03-05: {orderOnDate.OrderId}" : "No order found on that date.");

            var firstBigOrder = orders.FirstOrDefault(o => o.Amount > 150);
            Console.WriteLine(firstBigOrder != null ? $"First order >150: {firstBigOrder.OrderId}" : "No order >150 found.");

            
            Console.WriteLine("\n Quantifier Operators ");
            bool allOrdered = people.All(p => orders.Any(o => o.PersonId == p.Id));
            Console.WriteLine($"All people placed at least one order: {allOrdered}");

            bool anyHigh = orders.Any(o => o.Amount > 250);
            Console.WriteLine($"Any order >250: {anyHigh}");

            
            Console.WriteLine("\n Collection Conversion ");
            var orderDict = orders
                .GroupBy(o => people.First(p => p.Id == o.PersonId).Name)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var kv in orderDict)
                Console.WriteLine($"{kv.Key} has {kv.Value.Count} orders.");

            Console.WriteLine("----------------------------------");
        }
    }
}
