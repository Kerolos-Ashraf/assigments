using System.Collections.Generic;
using System.Reflection.Metadata;
using System.Threading;

namespace assigment_LINQ01
{
    internal class Program
    {
        static void Main(string[] args)
        {

            #region LINQ - Element Operators

            #region Q1 
            //1. Get first Product out of Stock 

            //var products = ListGenerator.ProductList;
            //var FirstOutofStock = products.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine($"first Product out of Stock: {FirstOutofStock}");
            #endregion

            #region Q2 
            //2. Return the first product whose Price > 1000, unless there is no match, in which case null is returned.

            //var products = ListGenerator.ProductList;
            //var Expensive = products.FirstOrDefault(p => p.UnitPrice > 1000);
            //Console.WriteLine(Expensive);


            #endregion

            #region Q3
            //Retrieve the second number greater than 5 

            //int[] arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var secondGreaterThan5 = arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            //Console.WriteLine(secondGreaterThan5);

            #endregion
            #endregion

            #region LINQ - Aggregate Operators

            #region Q1
            //Uses Count to get the number of odd numbers in the array

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var countOfOddNumbers = Arr.Count(n => n % 2 != 0);
            //Console.WriteLine(countOfOddNumbers);
            #endregion

            #region Q2
            //2. Return a list of customers and how many orders each has.
            //var CustomerOrderCount =
            //    from c in ListGenerator.CustomerList
            //    select new {c.CustomerID , Ordercount = c.Orders.Count() };
            //foreach (var item in CustomerOrderCount)
            //    Console.WriteLine(item);


            #endregion

            #region Q3
            //3. Return a list of categories and how many products each has

            //var result = ListGenerator.ProductList.GroupBy(p => p.Category)
            //    .Select(g => new { category = g.Key, count = g.Count() });

            //foreach (var item in result)
            //    Console.WriteLine(item);  



            #endregion

            #region Q4
            // 4. Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var total = Arr.Sum();
            //Console.WriteLine(total);


            #endregion

            #region Q5
            //5. Get the total number of characters of all words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //string[] words = File.ReadAllLines("dictionary_english.txt");

            //var totalChars = words.Sum(w => w.Length);
            //Console.WriteLine($"Total chars = {totalChars}");


            #endregion

            #region Q6
            //6. Get the length of the shortest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var minLen = words.Min(w => w.Length);
            //Console.WriteLine($"Shortest word length = {minLen}");



            #endregion

            #region Q7
            //7. Get the length of the longest word in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var maxLen = words.Max(w => w.Length);
            //Console.WriteLine($"Longest word length = {maxLen}");


            #endregion

            #region Q8
            //8. Get the average length of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First).

            //var avgLen = words.Average(w => w.Length);
            //Console.WriteLine($"Average word length = {avgLen}");


            #endregion

            #region Q9
            //9. Get the total units in stock for each product category.

            //var totalUnits = ListGenerator.ProductList
            //                    .GroupBy(p => p.Category)
            //                    .Select(g => new { Category = g.Key, TotalUnits = g.Sum(p => p.UnitsInStock) });

            //foreach (var item in totalUnits)
            //    Console.WriteLine($"{item.Category} : {item.TotalUnits}");




            #endregion

            #region Q10
            //10. Get the cheapest price among each category's products


            //var minPrice = ListGenerator.ProductList
            //                .GroupBy(p => p.Category)
            //                .Select(g => new { Category = g.Key, Cheapest = g.Min(p => p.UnitPrice) });

            //foreach (var item in minPrice)
            //    Console.WriteLine($"{item.Category} : {item.Cheapest}");



            #endregion

            #region Q11
            //11. Get the products with the cheapest price in each category (Use Let)

            //var result = from p in ListGenerator.ProductList
            //             group p by p.Category into g
            //             let minPrice = g.Min(x => x.UnitPrice)
            //             from prod in g
            //             where prod.UnitPrice == minPrice
            //             select new { prod.Category, prod.ProductName, prod.UnitPrice };

            //foreach (var item in result)
            //    Console.WriteLine($"{item.Category} : {item.ProductName} : {item.UnitPrice}");


            #endregion

            #region Q12
            //12. Get the most expensive price among each category's products.

            //var maxPrice = ListGenerator.ProductList
            //                .GroupBy(p => p.Category)
            //                .Select(g => new { Category = g.Key, MaxPrice = g.Max(p => p.UnitPrice) });

            //foreach (var item in maxPrice)
            //    Console.WriteLine($"{item.Category} : {item.MaxPrice}");


            #endregion

            #region Q13
            //13. Get the products with the most expensive price in each category.

            //var result = from p in ListGenerator.ProductList
            //             group p by p.Category into g
            //             let maxPrice = g.Max(x => x.UnitPrice)
            //             from prod in g
            //             where prod.UnitPrice == maxPrice
            //             select new { prod.Category, prod.ProductName, prod.UnitPrice };

            //foreach (var item in result)
            //    Console.WriteLine($"{item.Category} : {item.ProductName} : {item.UnitPrice}");



            #endregion

            #region Q14
            //14. Get the average price of each category's products.

            //var avgPrice = ListGenerator.ProductList
            //                .GroupBy(p => p.Category)
            //                .Select(g => new { Category = g.Key, AvgPrice = g.Average(p => p.UnitPrice) });

            //foreach (var item in avgPrice)
            //    Console.WriteLine($"{item.Category} : {item.AvgPrice}");



            #endregion



            #endregion

            #region LINQ - Ordering Operators

            #region Q1
            //1. Sort a list of products by name

            //var result = ListGenerator.ProductList.OrderBy(p => p.ProductName);

            //foreach (var item in result)
            //    Console.WriteLine(item);

            #endregion

            #region Q2
            //2. Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr.OrderBy(w => w, StringComparer.OrdinalIgnoreCase);

            //foreach (var word in result)
            //    Console.WriteLine(word);
            #endregion

            #region Q3
            //3. Sort a list of products by units in stock from highest to lowest.

            //var result = ListGenerator.ProductList
            //                .OrderByDescending(p => p.UnitsInStock);

            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #region Q4
            //4. Sort a list of digits, first by length of their name, and then alphabetically by the name itself.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight","nine"};
            //var result = Arr
            //    .OrderBy(w => w.Length)      
            //    .ThenBy(w => w);             

            //foreach (var word in result)
            //    Console.WriteLine(word);
            #endregion

            #region Q5
            //5. Sort first by-word length and then by a case-insensitive sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr
            //    .OrderBy(w => w.Length)                            
            //    .ThenBy(w => w, StringComparer.OrdinalIgnoreCase); 

            //foreach (var word in result)
            //    Console.WriteLine(word);

            #endregion

            #region Q6
            //6. Sort a list of products, first by category, and then by unit price, from highest to lowest.
            //var result = ListGenerator.ProductList
            //        .OrderBy(p => p.Category)                   
            //        .ThenByDescending(p => p.UnitPrice);        

            //foreach (var item in result)
            //    Console.WriteLine($"{item.Category} - {item.ProductName} - {item.UnitPrice}");


            #endregion

            #region Q7
            //7. Sort first by-word length and then by a case-insensitive descending sort of the words in an array.
            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = Arr
            //    .OrderBy(w => w.Length)                                   
            //    .ThenByDescending(w => w, StringComparer.OrdinalIgnoreCase); 

            //foreach (var word in result)
            //    Console.WriteLine(word);
            #endregion

            #region Q8
            //8. Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};
            //var result = Arr
            //    .Where(w => w.Length > 1 && w[1] == 'i') 
            //    .Reverse();                              

            //foreach (var word in result)
            //    Console.WriteLine(word);

            #endregion
            #endregion

            #region LINQ – Transformation Operators

            #region Q1
            //1.Return a sequence of just the names of a list of products.
            //var result = ListGenerator.ProductList.Select(x => x.ProductName);
            //foreach (var name in result)
            //    Console.WriteLine(name);
            #endregion

            #region Q2
            //2. Produce a sequence of the uppercase and lowercase versions of each word in the original array (Anonymous Types).
            //string[] words = { "aPPLE", "BlUeBeRrY", "cHeRry" };
            //var result = words.Select(w => new { upper = w.ToUpper(), lower = w.ToLower() });

            //foreach (var item in result)
            //    Console.WriteLine(item);


            #endregion

            #region Q3
            //3. Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.

            //var result = ListGenerator.ProductList.Select(p => new { price = p.UnitPrice, p.ProductName });
            //foreach (var item in result)
            //    Console.WriteLine(item);



            #endregion

            #region Q4
            //4. Determine if the value of int in an array matches their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Select((v, i) => new { v, M = (v == i) });
            //foreach (var item in result)
            //    Console.WriteLine($"{item.v} : {item.M}");

            #endregion

            #region Q5
            //5. Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };
            //var result = numbersA
            //        .SelectMany(a => numbersB,
            //    (a, b) => new { A = a, B = b })
            //            .Where(pair => pair.A < pair.B);

            //foreach (var item in result)
            //    Console.WriteLine($"A = {item.A}, B = {item.B}");


            #endregion

            #region Q6
            //6. Select all orders where the order total is less than 500.00.
            //var result = ListGenerator.CustomerList
            //    .SelectMany(c => c.Orders)
            //    .Where(o => o.Total < 500.00M);

            //foreach (var order in result)
            //    Console.WriteLine($"OrderID: {order.OrderID}, Date: {order.OrderDate}, Total: {order.Total}");

            #endregion


            #region Q7
            // 7.Select all orders where the order was made in 1998 or later.
            //var result = ListGenerator.CustomerList
            //    .SelectMany(c => c.Orders)
            //    .Where(o => o.OrderDate.Year >= 1998);

            //foreach (var order in result)
            //    Console.WriteLine($"OrderID: {order.OrderID}, Date: {order.OrderDate}, Total: {order.Total}");

            #endregion

            #endregion

        }
    }
}
