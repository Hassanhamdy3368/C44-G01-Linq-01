using C44_G01_Linq_01.ListGenerator;
using System.Runtime.Intrinsics.Arm;
using System.Threading;

namespace C44_G01_Linq_01
{
    internal class Program
    {
        static void Main(string[] args)
        {
            //====================Restriction Operators==========================
            #region Q1
            //var outOfStockProducts = ListGenerator.ListGenerators.ProductList
            //                      .Where(p => p.UnitsInStock == 0)
            //                      .ToList();

            //Console.WriteLine("Products that are out of stock:");
            //outOfStockProducts.ForEach(p => Console.WriteLine(p));
            #endregion
            #region Q2
            //var products = ListGenerator.ListGenerators.ProductList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3).ToList();
            //Console.WriteLine("Products that are out of stock:");
            //products.ForEach(p => Console.WriteLine(p));
            #endregion
            #region Q3
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var query = Arr
            //    .Select((name, index) => new { Digit = index, Name = name })   
            //    .Where(x => x.Name.Length < x.Digit);                         


            //foreach (var item in query)
            //{
            //    Console.WriteLine($"{item.Digit} -> {item.Name}");
            //}
            #endregion
            //====================Element Operators==========================
            #region Q1
            //var OutoFstock = ListGenerator.ListGenerators.ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            //if (OutoFstock != null)
            //{
            //    Console.WriteLine($"First out of stock product: {OutoFstock.ProductName}, Stock = {OutoFstock.UnitsInStock}");
            //}
            //else
            //{
            //    Console.WriteLine("No products are out of stock.");
            //}
            #endregion
            #region Q2
            //var FirstProduct = ListGenerator.ListGenerators.ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            //if (FirstProduct != null)
            //{
            //    Console.WriteLine($"First product with price greater than 1000: {FirstProduct.ProductName}, Price = {FirstProduct.UnitPrice}");
            //}
            //else
            //{
            //    Console.WriteLine("No products found with price greater than 1000.");
            //}
            //;
            #endregion
            #region Q3
            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var SecoundGreatestNumber = arr.Where(n=> n >5).Skip(1).FirstOrDefault();
            //Console.WriteLine($"The second largest number is: {SecoundGreatestNumber}");
            #endregion
            //====================Aggrargate Operators==========================
            #region Q1
            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var OddNumbersCount = arr.Where(n => n % 2 != 0).Count();
            //Console.WriteLine($"Count of odd numbers: {OddNumbersCount}");
            #endregion
            #region Q2
            //var numCustomers = from c in ListGenerator.ListGenerators.CustomerList
            //                   select new
            //                   {
            //                       CustomerName = c.CustomerName,
            //                       OrdersCount = c.Orders.Count()
            //                   };
            //foreach (var item in numCustomers)
            //{
            //    Console.WriteLine($"Customer: {item.CustomerName}, Orders Count: {item.OrdersCount}");
            //}
            #endregion
            #region Q3
            //var catigoriesProducts = from p in ListGenerator.ListGenerators.ProductList
            //                       group p by p.Category into g
            //                       select new
            //                       {
            //                           Category = g.Key,
            //                           ProductsCount = g.Count()
            //                       };
            //foreach (var item in catigoriesProducts)
            //{
            //    Console.WriteLine($"Category: {item.Category}, Products Count: {item.ProductsCount}");
            //}
            #endregion
            #region Q4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var TotalArr = Arr.Sum();
            //Console.WriteLine($"Total = {TotalArr}");
            #endregion
            #region Q5
            //string[] words = File.ReadAllLines("dictionary_english.txt");


            //int totalChars = words.Sum(w => w.Length);

            //Console.WriteLine($"Total number of characters in all words = {totalChars}");
            #endregion
            #region Q6
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //string shortestword = words.OrderBy(w => w.Length).First();
            //Console.WriteLine($"Shortest word = {shortestword}, Length = {shortestword.Length}");
            #endregion
            #region Q7
            //string[] words = File.ReadAllLines("dictionary_english.txt");
            //string Longestword = words.OrderByDescending(w => w.Length).First();
            //Console.WriteLine($"Longets word = {Longestword}, Length = {Longestword.Length}");
            #endregion
            #region Q8
            //string [] words = File.ReadAllLines("dictionary_english.txt");
            //var AverageLength = words.Average(w => w.Length);
            //Console.WriteLine($"Average length of words = {AverageLength}");
            #endregion
            //====================Ordering Operators==========================
            #region Q1
            // List<Product> products = ListGenerator.ListGenerators.ProductList;
            // var Sortedproducts = products.OrderBy(p => p.ProductName).ToList();
            // Console.WriteLine("Products ordered by price (descending) and name (ascending):");
            //foreach (var p in Sortedproducts)
            // {
            //     Console.WriteLine($"{p.ProductID} - {p.ProductName}");
            // }

            #endregion
            #region Q2
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Sortwords = Arr.OrderBy(w=> w , StringComparer.OrdinalIgnoreCase).ToArray();
            //Console.WriteLine("Case-insensitive sorted words:");
            //foreach (var word in Sortwords)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion
            #region Q3
            //List<Product> products = new List<Product>();
            //var SortedProducts = from p in ListGenerator.ListGenerators.ProductList
            //                     orderby p.UnitsInStock descending
            //                     select p;
            //foreach (var product in SortedProducts)
            //{
            //    Console.WriteLine($"{product.ProductName} - Units In Stock: {product.UnitsInStock}");
            //}
            #endregion
            #region Q4
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var SortedArr = Arr.OrderBy(p => p.Length).ThenBy(p => p);
            //foreach(var digit in SortedArr)
            //{
            //    Console.WriteLine(digit);
            //}
            #endregion
            #region Q5
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var Sortwaords = Arr.OrderBy(p => p.Length)
            //    .ThenBy(p=> p , StringComparer.OrdinalIgnoreCase);
            //foreach (var word in Sortwaords)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion
            #region Q6
            //List<Product> products = ListGenerator.ListGenerators.ProductList;
            //var SortedProducts = from p in products
            //                     orderby p.Category, p.UnitPrice descending
            //                     select p;
            //foreach (var product in SortedProducts)
            //{
            //                   Console.WriteLine($"{product.Category} - {product.ProductName} - Price: {product.UnitPrice}");
            //}

            #endregion
            #region Q7
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var sortedArr = from word in Arr
            //                orderby word.Length, word, StringComparer.OrdinalIgnoreCase descending
            //                select word;
            //foreach (var word in sortedArr)
            // {
            //    Console.WriteLine(word);
            //}

            #endregion
            #region Q8
            //string[] Arr = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Arr
            //    .Where(word => word.Length > 1 && word[1] == 'i') 
            //   ;                                      

            //foreach (var word in result)
            //{
            //    Console.WriteLine(word);
            //}
            #endregion
            //====================Transformation Operators==========================
            #region Q1
            //var productNames = ListGenerator.ListGenerators.ProductList.Select(p=> p.ProductName);
            //foreach (var name in productNames)
            //{
            //    Console.WriteLine(name);
            //}
            #endregion
            #region Q2
            //String[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var Result = words.Select(w => new 
            //{
            //    Upper = w.ToUpper(),
            //    Lower = w.ToLower()
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"Uppercase: {item.Upper}, Lowercase: {item.Lower}");
            //}
            #endregion
            #region Q3

            //var Result = ListGenerators.ProductList.Select(p => new
            //{
            //    p.ProductName,
            //    p.Category,
            //    price = p.UnitPrice
            //});
            //foreach (var item in Result)
            //{
            //    Console.WriteLine($"{item.ProductName} - {item.Category} - {item.price:C}");
            //}
            #endregion
            #region Q4
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //Console.WriteLine("Number:\tIn-place?");
            //for (int i = 0; i < Arr.Length; i++)
            //{
            //    bool inPlace = (Arr[i] == i);
            //    Console.WriteLine($"{Arr[i]}:\t{inPlace}");
            //}
            #endregion
            #region Q5
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //for (int i = 0; i < numbersA.Length; i++)
            //{
            //    for (int j = 0; j < numbersB.Length; j++)
            //    {
            //        if (numbersA[i] < numbersB[j])
            //        {
            //            Console.WriteLine($"{numbersA[i]} Is Less Than {numbersB[j]}");
            //        }
            //    }
            //}




            #endregion
            #region Q6
            //var cheapOrders = from c in ListGenerators.CustomerList
            //                  from o in c.Orders
            //                  where o.Total < 500
            //                  select new
            //                  {
            //                      CustomerName = c.CustomerName,
            //                      OrderID = o.OrderID,
            //                      Total = o.Total
            //                  };
            //foreach (var o in cheapOrders)
            //{
            //    Console.WriteLine(o);
            //}
            #endregion
            #region Q7
            //var Allorders = from c in ListGenerator.ListGenerators.CustomerList
            //                from o in c.Orders
            //                where o.OrderDate.Year >=  1998
            //                select new
            //                {
            //                    CustomerName = c.CustomerName,
            //                    OrderID = o.OrderID,
            //                    OrderDate = o.OrderDate
            //                };

            //foreach(var order in Allorders) 
            //{
            //    Console.WriteLine($"Customer: {order.CustomerName}, OrderID: {order.OrderID}, Date: {order.OrderDate.ToShortDateString()}");
            //}
            #endregion
            //====================Element Operators==========================
            #region Q1
            //var FristPronduct =  ListGenerator.ListGenerators.ProductList.Where(p => p.UnitsInStock == 0).FirstOrDefault();

            //if (FristPronduct != null)
            //    Console.WriteLine($"First out-of-stock product: {FristPronduct.ProductName}");
            //else
            //    Console.WriteLine("No out-of-stock product found.");
            #endregion
            #region Q2
            //var FirstProduct = ListGenerator.ListGenerators.ProductList.Where(p => p.UnitPrice > 1000).FirstOrDefault();
            //if (FirstProduct != null)
            //    Console.WriteLine($"Product: {FirstProduct.ProductName}, Price: {FirstProduct.UnitPrice}");
            //else
            //    Console.WriteLine("No product found with price > 1000");
            #endregion
            #region Q3
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var second = Arr.Where(n => n > 5)
                         .Skip(1)   
                         .FirstOrDefault(); 

            Console.WriteLine($"Second number greater than 5 = {second}");
            #endregion

        }
    }
}