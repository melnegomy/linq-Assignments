using System;
using System.Collections.Generic;
using System.Linq;

namespace LINQExercises
{
    #region Models

    class Product
    {
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public string Category { get; set; }
        public decimal UnitPrice { get; set; }
        public int UnitsInStock { get; set; }
    }

    class Order
    {
        public int OrderID { get; set; }
        public DateTime OrderDate { get; set; }
        public decimal Total { get; set; }
    }

    class Customer
    {
        public string CustomerID { get; set; }
        public string CompanyName { get; set; }
        public string Region { get; set; }
        public List<Order> Orders { get; set; }
    }

    #endregion

    #region Data

    static class DataSource
    {
        public static List<Product> GetProductList() => new List<Product>
        {
            new Product { ProductID=1,  ProductName="Chai",                  Category="Beverages",   UnitPrice=18.00m,  UnitsInStock=39  },
            new Product { ProductID=2,  ProductName="Chang",                 Category="Beverages",   UnitPrice=19.00m,  UnitsInStock=17  },
            new Product { ProductID=3,  ProductName="Aniseed Syrup",         Category="Condiments",  UnitPrice=10.00m,  UnitsInStock=13  },
            new Product { ProductID=4,  ProductName="Chef Anton's Cajun",    Category="Condiments",  UnitPrice=22.00m,  UnitsInStock=53  },
            new Product { ProductID=5,  ProductName="Chef Anton's Gumbo",    Category="Condiments",  UnitPrice=21.35m,  UnitsInStock=0   },
            new Product { ProductID=6,  ProductName="Grandma's Boysenberry", Category="Condiments",  UnitPrice=25.00m,  UnitsInStock=120 },
            new Product { ProductID=7,  ProductName="Uncle Bob's Organic",   Category="Produce",     UnitPrice=30.00m,  UnitsInStock=15  },
            new Product { ProductID=8,  ProductName="Northwoods Cranberry",  Category="Condiments",  UnitPrice=40.00m,  UnitsInStock=6   },
            new Product { ProductID=9,  ProductName="Mishi Kobe Niku",       Category="Meat/Poultry",UnitPrice=97.00m,  UnitsInStock=29  },
            new Product { ProductID=10, ProductName="Ikura",                 Category="Seafood",     UnitPrice=31.00m,  UnitsInStock=31  },
            new Product { ProductID=11, ProductName="Queso Cabrales",        Category="Dairy",       UnitPrice=21.00m,  UnitsInStock=22  },
            new Product { ProductID=12, ProductName="Queso Manchego",        Category="Dairy",       UnitPrice=38.00m,  UnitsInStock=86  },
            new Product { ProductID=13, ProductName="Konbu",                 Category="Seafood",     UnitPrice=6.00m,   UnitsInStock=24  },
            new Product { ProductID=14, ProductName="Tofu",                  Category="Produce",     UnitPrice=23.25m,  UnitsInStock=35  },
            new Product { ProductID=15, ProductName="Genen Shouyu",          Category="Condiments",  UnitPrice=15.50m,  UnitsInStock=39  },
            new Product { ProductID=16, ProductName="Pavlova",               Category="Confections", UnitPrice=17.45m,  UnitsInStock=29  },
            new Product { ProductID=17, ProductName="Alice Mutton",          Category="Meat/Poultry",UnitPrice=39.00m,  UnitsInStock=0   },
            new Product { ProductID=18, ProductName="Carnarvon Tigers",      Category="Seafood",     UnitPrice=62.50m,  UnitsInStock=42  },
            new Product { ProductID=19, ProductName="Teatime Choc Biscuits", Category="Confections", UnitPrice=9.20m,   UnitsInStock=25  },
            new Product { ProductID=20, ProductName="Sir Rodney's Marmalade",Category="Confections", UnitPrice=81.00m,  UnitsInStock=40  },
        };

        public static List<Customer> GetCustomerList() => new List<Customer>
        {
            new Customer
            {
                CustomerID="ALFKI", CompanyName="Alfreds Futterkiste", Region="WA",
                Orders = new List<Order>
                {
                    new Order { OrderID=10643, OrderDate=new DateTime(1997, 8, 25),  Total=814.50m  },
                    new Order { OrderID=10692, OrderDate=new DateTime(1997, 10, 3),  Total=878.00m  },
                    new Order { OrderID=10835, OrderDate=new DateTime(1998, 1, 15),  Total=845.80m  },
                }
            },
            new Customer
            {
                CustomerID="ANATR", CompanyName="Ana Trujillo", Region=null,
                Orders = new List<Order>
                {
                    new Order { OrderID=10308, OrderDate=new DateTime(1996, 9, 18),  Total=88.80m   },
                    new Order { OrderID=10625, OrderDate=new DateTime(1997, 8, 8),   Total=479.75m  },
                    new Order { OrderID=10759, OrderDate=new DateTime(1997, 11, 28), Total=320.00m  },
                }
            },
            new Customer
            {
                CustomerID="ANTON", CompanyName="Antonio Moreno", Region=null,
                Orders = new List<Order>
                {
                    new Order { OrderID=10365, OrderDate=new DateTime(1996, 11, 27), Total=403.20m  },
                    new Order { OrderID=10682, OrderDate=new DateTime(1997, 9, 25),  Total=375.50m  },
                }
            },
        };
    }

    #endregion

    class Program
    {
        static void Main(string[] args)
        {
            var ProductList = DataSource.GetProductList();
            var customers = DataSource.GetCustomerList();

            #region Q1 - Get all products from the "Seafood" category
            Console.WriteLine("=== Q1: Seafood Products ===");

            var seafood = ProductList
                .Where(p => p.Category == "Seafood")
                .Select(p => new { p.ProductName, p.UnitPrice });

            foreach (var p in seafood)
                Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice:C}");

            var seafoodQ =
                from p in ProductList
                where p.Category == "Seafood"
                select p;

            foreach (var p in seafoodQ)
                Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice:C}");
            #endregion

            #region Q2 - Get a list of only the product names
            Console.WriteLine("\n=== Q2: Product Names Only ===");

            var names = ProductList.Select(p => p.ProductName);

            foreach (var name in names)
                Console.WriteLine(name);

            var namesQ =
                from p in ProductList
                select p.ProductName;

            foreach (var name in namesQ)
                Console.WriteLine(name);
            #endregion

            #region Q3 - Sort all products by UnitPrice ascending
            Console.WriteLine("\n=== Q3: Products Sorted by Price (Ascending) ===");

            var sortedByPrice = ProductList.OrderBy(p => p.UnitPrice);

            foreach (var p in sortedByPrice)
                Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice:C}");

            var sortedByPriceQ =
                from p in ProductList
                orderby p.UnitPrice
                select p;

            foreach (var p in sortedByPriceQ)
                Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice:C}");
            #endregion

            #region Q4 - Get all products where UnitPrice is between 10 and 30
            Console.WriteLine("\n=== Q4: Products with Price Between 10 and 30 ===");

            var inRange = ProductList
                .Where(p => p.UnitPrice >= 10 && p.UnitPrice <= 30);

            foreach (var p in inRange)
                Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice:C}");

            var inRangeQ =
                from p in ProductList
                where p.UnitPrice >= 10 && p.UnitPrice <= 30
                select p;

            foreach (var p in inRangeQ)
                Console.WriteLine($"Name: {p.ProductName}, Price: {p.UnitPrice:C}");
            #endregion

            #region Q5 - Get in-stock products in the "Condiments" category
            Console.WriteLine("\n=== Q5: In-Stock Condiments ===");

            var condiments = ProductList
                .Where(p => p.UnitsInStock > 0 && p.Category == "Condiments");

            foreach (var p in condiments)
                Console.WriteLine($"Name: {p.ProductName}, Stock: {p.UnitsInStock}");

            var condimentsQ =
                from p in ProductList
                where p.UnitsInStock > 0 && p.Category == "Condiments"
                select p;

            foreach (var p in condimentsQ)
                Console.WriteLine($"Name: {p.ProductName}, Stock: {p.UnitsInStock}");
            #endregion

            #region Q6 - Anonymous type: Name, Price, StockStatus
            Console.WriteLine("\n=== Q6: Anonymous Type with StockStatus ===");

            var withStatus = ProductList.Select(p => new
            {
                Name = p.ProductName,
                Price = p.UnitPrice,
                StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
            });

            foreach (var item in withStatus)
                Console.WriteLine($"Name: {item.Name}, Price: {item.Price:C}, Status: {item.StockStatus}");

            var withStatusQ =
                from p in ProductList
                select new
                {
                    Name = p.ProductName,
                    Price = p.UnitPrice,
                    StockStatus = p.UnitsInStock > 0 ? "Available" : "Out of Stock"
                };

            foreach (var item in withStatusQ)
                Console.WriteLine($"Name: {item.Name}, Price: {item.Price:C}, Status: {item.StockStatus}");
            #endregion

            #region Q7 - Print each product's name with its 1-based position
            Console.WriteLine("\n=== Q7: Products with Position (1-based) ===");

            var indexed = ProductList
                .Select((p, i) => new { Position = i + 1, p.ProductName });

            foreach (var item in indexed)
                Console.Write($"{item.Position}. {item.ProductName}, ");
            #endregion

            #region Q8 - Sort by Category ascending, then UnitPrice descending
            Console.WriteLine("\n\n=== Q8: Sort by Category ASC then Price DESC ===");

            var sortedCatPrice = ProductList
                .OrderBy(p => p.Category)
                .ThenByDescending(p => p.UnitPrice);

            foreach (var p in sortedCatPrice)
                Console.WriteLine($"[{p.Category}] {p.ProductName} - {p.UnitPrice:C}");

            var sortedCatPriceQ =
                from p in ProductList
                orderby p.Category, p.UnitPrice descending
                select p;

            foreach (var p in sortedCatPriceQ)
                Console.WriteLine($"[{p.Category}] {p.ProductName} - {p.UnitPrice:C}");
            #endregion

            #region Q9 - Beverages sorted by UnitsInStock descending
            Console.WriteLine("\n=== Q9: Beverages Sorted by Stock DESC ===");

            var beverages = ProductList
                .Where(p => p.Category == "Beverages")
                .OrderByDescending(p => p.UnitsInStock);

            foreach (var p in beverages)
                Console.WriteLine($"Name: {p.ProductName}, Stock: {p.UnitsInStock}");

            var beveragesQ =
                from p in ProductList
                where p.Category == "Beverages"
                orderby p.UnitsInStock descending
                select p;

            foreach (var p in beveragesQ)
                Console.WriteLine($"Name: {p.ProductName}, Stock: {p.UnitsInStock}");
            #endregion

            #region Q10 - Compound from clause: orders placed in 1997 or later
            Console.WriteLine("\n=== Q10: Orders from 1997 or Later ===");

            var orders1997 =
                from c in customers
                from ord in c.Orders
                where ord.OrderDate.Year >= 1997
                select new
                {
                    c.CustomerID,
                    ord.OrderDate
                };

            foreach (var o in orders1997)
                Console.WriteLine($"CustomerID: {o.CustomerID}, Date: {o.OrderDate:d}");

            var orders1997M = customers
                .SelectMany(c => c.Orders,
                            (c, ord) => new { c.CustomerID, ord.OrderDate })
                .Where(x => x.OrderDate.Year >= 1997);

            foreach (var o in orders1997M)
                Console.WriteLine($"CustomerID: {o.CustomerID}, Date: {o.OrderDate:d}");
            #endregion

            #region Q11 - Show position number alongside ProductName
            Console.WriteLine("\n=== Q11: Position Alongside ProductName ===");

            var indexedProducts = ProductList
                .Select((p, i) => new { Pos = i + 1, p.ProductName });

            foreach (var item in indexedProducts)
                Console.WriteLine($"  {item.Pos,3}. {item.ProductName}");
            #endregion

            #region Q12 - Sort string array by word length, then case-insensitive alphabetically
            Console.WriteLine("\n=== Q12: Sort Words by Length then Alphabetically ===");

            string[] arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            var sortedWords = arr
                .OrderBy(w => w.Length)
                .ThenBy(w => w, StringComparer.OrdinalIgnoreCase);

            foreach (var w in sortedWords)
                Console.WriteLine(w);

            var sortedWordsQ =
                from w in arr
                orderby w.Length, w.ToLowerInvariant()
                select w;

            foreach (var w in sortedWordsQ)
                Console.WriteLine(w);
            #endregion

            #region Q13 - Digit words whose 2nd letter is 'i', reversed from original order
            Console.WriteLine("\n=== Q13: Digits with 2nd Letter 'i' (Reversed) ===");

            string[] digits = { "zero", "one", "two", "three",
                                 "four", "five", "six", "seven",
                                 "eight", "nine" };

            var result = digits
                .Where(d => d.Length > 1 && d[1] == 'i')
                .Reverse();

            foreach (var d in result)
                Console.WriteLine(d);

            var resultQ =
                from d in digits
                where d.Length > 1 && d[1] == 'i'
                select d;

            foreach (var d in resultQ.Reverse())
                Console.WriteLine(d);
            #endregion
        }
    }
}