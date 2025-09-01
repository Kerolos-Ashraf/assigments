using assigment_LINQ01;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using static System.Net.Mime.MediaTypeNames;

namespace assigment_LINQ02
{
    internal class Program
    {
        static void Main(string[] args)
        {
            var ProductList = ListGenerator.ProductList;
            var CustomerList = ListGenerator.CustomerList;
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

            #region LINQ - Set Operators

            #region Q1
            //1. Find the unique Category names from Product List
            var q1 = ProductList.Select(p => p.Category).Distinct();
            #endregion

            #region Q2
            //2. Produce a Sequence containing the unique first letter from both product and customer names.
            var q2 = ProductList.Select(p => p.ProductName[0])
                                 .Union(CustomerList.Select(c => c.CustomerName[0]));
            #endregion

            #region Q3
            //3. Create one sequence that contains the common first letter from both product and customer names.
            var q3 = ProductList.Select(p => p.ProductName[0])
                                 .Intersect(CustomerList.Select(c => c.CustomerName[0]));
            #endregion

            #region Q4
            //4. Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            var q4 = ProductList.Select(p => p.ProductName[0])
                                 .Except(CustomerList.Select(c => c.CustomerName[0]));
            #endregion

            #region Q5
            //5. Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            var q5 = ProductList.Select(p => p.ProductName.Substring(p.ProductName.Length - 3))
                                 .Concat(CustomerList.Select(c => c.CustomerName.Substring(c.CustomerName.Length - 3)));
            #endregion
            #endregion

            #region LINQ - Quantifiers
            string[] dict = File.ReadAllLines("dictionary_english.txt");

            #region Q1
            //1. Determine if any of the words in dictionary_english.txt (Read dictionary_english.txt into Array of String First) contain the substring 'ei'.

            var q10 = dict.Any(w => w.Contains("ei"));
            #endregion

            #region Q2
            //2. Return a grouped a list of products only for categories that have at least one product that is out of stock.

            var q20 = ProductList.GroupBy(p => p.Category)
                                 .Where(g => g.Any(p => p.UnitsInStock == 0))
                                 .Select(g => new { g.Key, Products = g.ToList() });
            #endregion

            #region Q3
            //3. Return a grouped a list of products only for categories that have all of their products in stock.
            var q30 = ProductList.GroupBy(p => p.Category)
                                 .Where(g => g.All(p => p.UnitsInStock > 0))
                                 .Select(g => new { g.Key, Products = g.ToList() });
            #endregion
            #endregion

            #region LINQ - Grouping Operators
            List<int> numbers = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            #region Q1
            //Use group by to partition a list of numbers by their remainder when divided by 5
            var q26 = numbers.GroupBy(n => n % 5)
                             .Select(g => new { Remainder = g.Key, Numbers = g.ToList() });
            #endregion

            #region Q2
            //Uses group by to partition a list of words by their first letter.
            //Use dictionary_english.txt for Input
             var q27 = dict.GroupBy(w => w[0])
                          .Select(g => new { FirstLetter = g.Key, Words = g.ToList() });
            #endregion

            #region Q3
            /*Consider this Array as an Input
            String[] Arr = { "from", "salt", "earn", " last", "near", "form" };
            Use Group By with a custom comparer that matches words that are consists of the same Characters Together*/
            
            string[] Arr2 = { "from", "salt", "earn", "last", "near", "form" };

            var q28 = Arr2.GroupBy(w => String.Concat(w.OrderBy(c => c)))
                          .Select(g => new { Key = g.Key, Words = g.ToList() });
            #endregion
            #endregion


        }
    }
}
