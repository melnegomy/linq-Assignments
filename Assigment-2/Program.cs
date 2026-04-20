using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQCourse
{
    #region SELECT & DISTINCT
    public class SelectAndDistinct
    {
        public void Problem1(List<Product> products)
        {
            var top3Expensive = products
                .OrderByDescending(p => p.UnitPrice)
                .Take(3)
                .ToList();
        }

        public void Problem12(List<Product> products)
        {
            var distinctCategories = products
                .Select(p => p.Category)
                .Distinct()
                .ToList();
        }
    }
    #endregion

    #region PAGING
    public class Paging
    {
        public void Problem2(List<Product> products)
        {
            int pageSize = 5;
            int pageNumber = 2;

            var page2 = products
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToList();
        }
    }
    #endregion

    #region STREAMING
    public class Streaming
    {
        public void Problem3(List<Product> products)
        {
            var cheapProducts = products
                .OrderBy(p => p.UnitPrice)
                .TakeWhile(p => p.UnitPrice < 25)
                .ToList();
        }
    }
    #endregion

    #region AGGREGATE
    public class Aggregate
    {
        public void Problem4(List<Product> products)
        {
            bool allInStock = products
                .Where(p => p.Category == "Seafood")
                .All(p => p.UnitsInStock > 0);
        }

        public void Problem10(List<Product> products)
        {
            int totalUnits = products
                .Sum(p => p.UnitsInStock);
        }

        public void Problem11(List<Product> products)
        {
            decimal cheapest = products.Min(p => p.UnitPrice);
            decimal mostExpensive = products.Max(p => p.UnitPrice);
        }
    }
    #endregion

    #region SEARCH & FIND
    public class SearchAndFind
    {
        public void Problem5()
        {
            int[] ids = { 3, 9, 13, 18 };
            bool contains9 = ids.Contains(9);
        }

        public void Problem16(List<Product> products)
        {
            var firstExpensive = products
                .First(p => p.UnitPrice > 50);
        }

        public void Problem17(List<Product> products)
        {
            var firstVeryExpensive = products
                .FirstOrDefault(p => p.UnitPrice > 500);
        }
    }
    #endregion

    #region GROUP BY
    public class GroupBy
    {
        public void Problem6(List<Product> products)
        {
            var grouped = products
                .GroupBy(p => p.Category)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToList();

            foreach (var group in grouped)
                Console.WriteLine($"{group.Category}: {group.Count}");
        }

        public void Problem7(List<Product> products)
        {
            var grouped = products
                .GroupBy(p => p.Category)
                .Select(g => new
                {
                    Category = g.Key,
                    ProductNames = g.Select(p => p.ProductName).ToList()
                })
                .ToList();

            foreach (var group in grouped)
            {
                Console.WriteLine($"{group.Category}:");
                foreach (var name in group.ProductNames)
                    Console.WriteLine($"  - {name}");
            }
        }

        public void Problem8(List<Product> products)
        {
            var categoriesWithMany = products
                .GroupBy(p => p.Category)
                .Where(g => g.Count() > 3)
                .Select(g => new { Category = g.Key, Count = g.Count() })
                .ToList();
        }

        public void Problem9(List<Customer> customers, List<Order> orders)
        {
            var groupedByCountry = from customer in customers
                                   join order in orders on customer.CustomerID equals order.CustomerID
                                   group new { customer, order } by customer.Country into g
                                   select new
                                   {
                                       Country = g.Key,
                                       Count = g.Count(),
                                       TotalOrderValue = g.Sum(x => x.order.OrderValue)
                                   };
        }
    }
    #endregion

    #region SET OPERATIONS
    public class SetOperations
    {
        public void Problem13()
        {
            int[] setA = { 1, 3, 5, 7, 9, 11, 13 };
            int[] setB = { 3, 6, 9, 12, 15, 13 };

            var difference = setA.Except(setB).ToList();
        }

        public void Problem14()
        {
            string[] list1 = { "Germany", "France", "UK", "Spain" };
            string[] list2 = { "france", "SPAIN", "Italy" };

            var difference = list1
                .Except(list2, StringComparer.OrdinalIgnoreCase)
                .ToList();
        }
    }
    #endregion

    #region LOOKUP & DICTIONARY
    public class LookupAndDictionary
    {
        public void Problem15(List<Product> products)
        {
            var productDict = products
                .ToDictionary(p => p.ProductID, p => p);

            if (productDict.TryGetValue(18, out var product))
                Console.WriteLine($"Product: {product.ProductName}");
        }
    }
    #endregion

    #region GENERATE
    public class Generate
    {
        public void Problem18()
        {
            var row = Enumerable.Range(1, 10)
                .Select(i => 7 * i)
                .ToList();

            Console.WriteLine(string.Join(", ", row));
        }

        public void Problem19()
        {
            var evenNumbers = Enumerable.Range(1, 30)
                .Where(i => i % 2 == 0)
                .ToList();
        }
    }
    #endregion

    #region COMBINE
    public class Combine
    {
        public void Problem20(List<Product> products, List<Customer> customers)
        {
            var combined = products
                .Take(3)
                .Select(p => p.ProductName)
                .Concat(customers
                    .Take(3)
                    .Select(c => c.CompanyName))
                .ToList();
        }

        public void Problem21(List<Product> products, List<Customer> customers)
        {
            var pairs = products
                .Zip(customers, (p, c) => $"{p.ProductName} sold to {c.CompanyName}")
                .ToList();

            foreach (var pair in pairs)
                Console.WriteLine(pair);
        }
    }
    #endregion

    public class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public decimal UnitPrice { get; set; }
        public string Category { get; set; }
        public int UnitsInStock { get; set; }
    }

    public class Customer
    {
        public string CustomerID { get; set; }
        public string CompanyName { get; set; }
        public string Country { get; set; }
    }

    public class Order
    {
        public int OrderID { get; set; }
        public string CustomerID { get; set; }
        public decimal OrderValue { get; set; }
    }
}