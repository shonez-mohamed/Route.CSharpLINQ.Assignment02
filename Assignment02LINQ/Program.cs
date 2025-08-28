using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data.SqlTypes;
using System.Runtime.Intrinsics.X86;
using System.Text.RegularExpressions;
using System.Threading;
using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Assignment02LINQ.Data.ListGenerators;

namespace Assignment02LINQ
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // Assignment 02 LINQ

            #region LINQ - Element Operators 

            // 1.Get first Product out of Stock
            var FirstOutOfStock = ProductList.FirstOrDefault(p => p.UnitsInStock == 0);
            Console.WriteLine(FirstOutOfStock);
            // 2.Return the first product whose Price > 1000, unless there is no match, in which case null is returned.
            var FirstProductGreaterThan1000 = ProductList.FirstOrDefault(p => p.UnitPrice > 1000);
            Console.WriteLine(FirstProductGreaterThan1000);
            // 3.Retrieve the second number greater than 5
            int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var SecondGreaterThan5 = Arr.Where(n => n > 5).Skip(1).FirstOrDefault();
            Console.WriteLine(SecondGreaterThan5);

            #endregion

            #region LINQ - Aggregate Operators

            // 1.Uses Count to get the number of odd numbers in the array
            int[] Arr1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var CountOfOddNumbers = Arr1.Count(n => n % 2 != 0);
            Console.WriteLine(CountOfOddNumbers);
            // 2.Return a list of customers and how many orders each has. 
            var CustomersAndOrders = CustomerList.Select(c => new
            {
                c.CustomerID,
                OrderCount = c.Orders.Count()
            });
            foreach(var c in CustomersAndOrders)
                Console.WriteLine(c);

            // 3.Return a list of categories and how many products each has
            var CategoriesAndProducts = ProductList.GroupBy(p => p.Category).Select(c => new
            {
                Category = c.Key,
                ProductCount = c.Count()
            });
            foreach (var c in CategoriesAndProducts)
                Console.WriteLine(c);

            // 4.Get the total of the numbers in an array. 
            int[] Arr2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var TotalOfNumbers = Arr2.Sum();
            Console.WriteLine(TotalOfNumbers);

            // 5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            string[] dictionary_english = File.ReadAllLines("dictionary_english.txt");
            var TotalChars = dictionary_english.Sum(x => x.Length);
            Console.WriteLine(TotalChars);

            // 6.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            var ShortestWord = dictionary_english.Min(x =>  x.Length);
            Console.WriteLine(ShortestWord);
            
            // 7.Get the length of the longest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            var LongestWord = dictionary_english.Max(x => x.Length);
            Console.WriteLine(LongestWord);

            // 8.Get the average length of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            var AverageLength = dictionary_english.Average(x => x.Length);
            Console.WriteLine(AverageLength);

            // 9.Get the total units in stock for each product category.
            var TotalUnits = ProductList.GroupBy(p => p.Category).Select(c => new
            {
                Category = c.Key,
                TotalUnitsInStock = c.Sum(p => p.UnitsInStock)
            });
            foreach (var c in TotalUnits)
                Console.WriteLine(c);

            // 10.Get the cheapest price among each category's products 
            var CheapestPrice = ProductList.GroupBy(p => p.Category).Select(c => new
            {
                Category = c.Key,
                CheapestPrice = c.Min(p => p.UnitPrice)
            });
            foreach (var c in CheapestPrice)
                Console.WriteLine(c);

            // 11.Get the products with the cheapest price in each category(Use Let)

            // 12.Get the most expensive price among each category's products. 
            var ExpensivePrice = ProductList.GroupBy(p => p.Category).Select(c => new
            {
                Category = c.Key,
                ExpensivePrice = c.Max(p => p.UnitPrice)
            });

            // 13.Get the products with the most expensive price in each category.
            
            // 14.Get the average price of each category's products.
            var AveragePrice = ProductList.GroupBy(p => p.Category).Select(c => new
            {
                Category = c.Key,
                AveragePrice = c.Average(p => p.UnitPrice)
            });

            #endregion

            #region LINQ - Set Operators

            // 1.Find the unique Category names from Product List
            var UniqueCategoryNames = ProductList.Select(p => p.Category).Distinct();
            foreach (var category in UniqueCategoryNames)
                Console.WriteLine(category);

            // 2.Produce a Sequence containing the unique first letter from both product and customer names.
            var UniqueFirstLetters = ProductList.Select(p => p.ProductName[0]).Union(CustomerList.Select(c => c.CustomerName[0]));
            foreach (var category in UniqueFirstLetters)
                Console.WriteLine(category);

            // 3.Create one sequence that contains the common first letter from both product and customer names. 
            var CommonFirstLetters = ProductList.Select(p => p.ProductName[0]).Intersect(CustomerList.Select(c => c.CustomerName[0]));
            foreach (var category in CommonFirstLetters)
                Console.WriteLine(category);

            // 4.Create one sequence that contains the first letters of product names that are not also first letters of customer names.
            var FirstLettersNotInCustomers = ProductList.Select(p => p.ProductName[0]).Except(CustomerList.Select(c => c.CustomerName[0]));
            foreach (var category in FirstLettersNotInCustomers)
                Console.WriteLine(category);

            // 5.Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates 


            #endregion

            #region LINQ - Partitioning Operators

            // 1.Get the first 3 orders from customers in Washington
            var First3Orders = CustomerList.Where(c => c.Region == "Washington").SelectMany(c => c.Orders).Take(3); 
            foreach(var order in First3Orders)
                Console.WriteLine(order);

            // 2.Get all but the first 2 orders from customers in Washington.
            var GetAllSkip2 = CustomerList.Where(c => c.Region == "Washington").SelectMany(c => c.Orders).Skip(2);
            foreach (var c in GetAllSkip2)
                Console.WriteLine(c);

            // 3.Return elements starting from the beginning of the array until a number is hit that is less than its position in the array. 
            int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var NumLessIndex = numbers.TakeWhile((x , i) => x < i);
            foreach(var num in NumLessIndex)
                Console.WriteLine(num);

            // 4.Get the elements of the array starting from the first element divisible by 3.
            int[] numbers1 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var DivisibleBy3 = numbers1.SkipWhile(x => x % 3 == 1);
            foreach(var num in DivisibleBy3)
                Console.WriteLine(num);

            // 5.Get the elements of the array starting from the first element less than its position. 
            int[] numbers2 = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            var NumLeesIndex = numbers2.SkipWhile((x , i) => x < i);
            foreach(var num in NumLeesIndex)
                Console.WriteLine(num);

            #endregion

            #region LINQ - Quantifiers

            // 1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            var ContainEI = dictionary_english.Any(p => p.Contains("ei"));
            Console.WriteLine(ContainEI);

            // 2.Return a grouped a list of products only for categories that have at least one product that is out of stock.
            // var GroupedOutOfStock = ProductList.GroupBy(p => p.Category).Any(p => p.UnitsInStock == 0);

            // 3.Return a grouped a list of products only for categories that have all of their products in stock.
            // var GroupedOutOfStock = ProductList.GroupBy(p => p.Category).All(p => p.UnitsInStock > 0);

            #endregion

            #region LINQ – Grouping Operators

            // 1.Use group by to partition a list of numbers by their remainder when divided by 5
            List<int> numbers3 = new List<int> { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 };
            var GroupedByRemainder = numbers3.GroupBy(n => n % 5);
            foreach (var group in GroupedByRemainder)
            {
                Console.WriteLine($"Numbers with a remainder of {group.Key} when divided by 5:");
                foreach (var number in group)
                {
                    Console.WriteLine(number);
                }
            }

            // 2.Uses group by to partition a list of words by their first letter. Use dictionary_english.txt for Input
            var GroupByFirstLetter = dictionary_english.GroupBy(p => p[0]);
            foreach (var group in GroupByFirstLetter)
            {
                Console.WriteLine($"Words that start with the letter '{group.Key}':");
                foreach (var word in group)
                {
                    Console.WriteLine(word);
                }
            }

            // 3.Consider this Array as an Input
            string[] Arr3 = { "from", "salt", "earn", " last", "near", "form"};
            // Use Group By with a custom comparer that matches words that are consists of the same Characters Together
            

            #endregion
        }
    }
}
