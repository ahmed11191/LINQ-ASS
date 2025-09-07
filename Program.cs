using static LINQ_ASS_02.ListGenerator;
namespace LINQ_ASS_02
{

    class EqualityComparer : IEqualityComparer<string>
    {
        public bool Equals(string? x, string? y)
        {
            return Sort(x) == Sort(y);
        }

        public int GetHashCode(string obj)
        {
            return Sort(obj).GetHashCode();
        }


        string Sort(string obj)
        {
            var word = obj.ToCharArray();
            Array.Sort(word);
            return new string(word);
        }
    }
    class CustomComparer : IComparer<string>
    {
        public int Compare(string? x, string? y)
        {
            return string.Compare(x, y, StringComparison.OrdinalIgnoreCase);
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {


            #region Restriction Oprators
            #region Find product Out Of Stock
            //var result = ProductsList.Where(p => p.UnitsInStock == 0);

            //foreach (var Product in result)
            //{
            //    Console.WriteLine(Product);

            //}


            #endregion
            #region Fond product in stock && cost more than 3
            //var result = ProductsList.Where(p => p.UnitsInStock > 0 && p.UnitPrice > 3.00m);

            //foreach (var Product in result)
            //{
            //    Console.WriteLine(Product);

            //}
            #endregion
            #region number whose name is short than name

            //String[] Arr1 = { "Zero", "one", "two", "three", "four", "five", "Six", "Seven", "eight", "nine" };

            //var result = Arr1.Where((n, i) => n.Length < i);

            //foreach (var Product in result)
            //{
            //    Console.WriteLine(Product);
            //}
            #endregion
            #endregion

            #region Element Operators
            #region Frist product out o stock

            //var result = ProductsList.FirstOrDefault(p => p.UnitsInStock == 0);
            //Console.WriteLine( result);   

            #endregion

            #region fist product whose price >1000
            //var result = ProductsList.FirstOrDefault(p => p.UnitPrice > 1000);

            //Console.WriteLine(result);

            #endregion

            #region retrieve thr second number greater than 5

            int[] Arr2 = { 5, 4, 1, 3, 9, 7, 6, 8, 2, 0 };
            var result = Arr2.Where(n => n > 5).ElementAt(1);
            Console.WriteLine(result);
            #endregion
            #endregion

            #region LINQ - Aggregate Operators

            #region 1-Uses Count to get the number of odd numbers in the array
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Count(i => i % 2 != 0);
            //Console.WriteLine(result);

            #endregion

            #region 2.Return  customers and how many orders each has.
            //var result = CustomerList.Select(c => new
            //{
            //    c.CustomerName,
            //    OrderCount = c.Orders.Count()
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.CustomerName} has {item.OrderCount} orders");
            //}
            #endregion

            #region 3.Return a list of categories and how many products each has
            //var result = ProductList.Select(p => new
            //{
            //    Category = p.Category,
            //    NumberOfProducts = ProductList.Count(c => c.Category == p.Category)
            //}).ToHashSet();

            //foreach(var item in result)
            //{
            //    Console.WriteLine($"{item.Category} has {item.NumberOfProducts} Products");
            //}

            #endregion

            #region 4.Get the total of the numbers in an array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = Arr.Sum();
            //Console.WriteLine(result);

            #endregion

            #region 5.Get the total number of characters of all words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            //var words = File.ReadAllLines("dictionary_english.txt");
            //var result = words.Sum(w => w.Length);
            //Console.WriteLine(result);

            #endregion

            #region 6.Get the total units in stock for each product category.
            //var result = ProductList.GroupBy(p => p.Category).Select(p => new
            //{
            //    category = p.Key,
            //    UnitInStock = p.Sum(x => x.UnitsInStock)
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.category} has {item.UnitInStock} units in stock");
            //}

            #endregion

            #region 7.Get the length of the shortest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).
            //var words = File.ReadAllLines("dictionary_english.txt");
            //var result = words.Min(w => w.Length);
            //Console.WriteLine(result);

            #endregion

            #region 8.Get the cheapest price among each category's products
            //var result = ProductList.GroupBy(p => p.Category).Select(p => new
            //{
            //    category = p.Key,
            //    CheapestPrice = p.Min(x => x.UnitPrice)
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Cheapest price in {item.category} is {item.CheapestPrice}");
            //}

            #endregion

            #region 9.Get the products with the cheapest price in each category(Use Let)
            //var result = from p in ProductList
            //             group p by p.Category
            //              into pc
            //             let cheapest = pc.Where(p => p.UnitPrice == pc.Min(p => p.UnitPrice))
            //             select cheapest;

            //foreach (var item in result)
            //{
            //    foreach (var i in item)
            //    {
            //        Console.WriteLine($"Category {i.Category}, unitPrice {i.UnitPrice}, ProductName {i.ProductName}");
            //    }
            //}

            #endregion

            #region 10.Get the length of the longest word in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //var words = File.ReadAllLines("dictionary_english.txt");
            //var result = words.Max(w => w.Length);
            //Console.WriteLine(result);

            #endregion

            #region 11.Get the most expensive price among each category's products.
            //var result = ProductList.GroupBy(p => p.Category).Select(p => new
            //{
            //    category = p.Key,
            //    MostExpensivePrice = p.Max(x => x.UnitPrice)
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Most Expensive Price in {item.category} is {item.MostExpensivePrice}");
            //}

            #endregion

            #region 12.Get the products with the most expensive price in each category.
            //var result = from p in ProductList
            //             group p by p.Category
            //              into pc
            //             let MostExpensive = pc.Where(p => p.UnitPrice == pc.Max(p => p.UnitPrice))
            //             select MostExpensive;

            //foreach (var item in result)
            //{
            //    foreach (var i in item)
            //    {
            //        Console.WriteLine($"Category {i.Category}, unitPrice {i.UnitPrice}, ProductName {i.ProductName}");
            //    }
            //}



            #endregion

            #region 13.Get the average length of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First).

            //var words = File.ReadAllLines("dictionary_english.txt");
            //var result = words.Average(w => w.Length);
            //Console.WriteLine(result);

            #endregion

            #region 14.Get the average price of each category's products.
            //var result = ProductList.GroupBy(p => p.Category).Select(p => new
            //{
            //    category = p.Key,
            //    AvgPrice = p.Average(x => x.UnitPrice)
            //});
            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Cheapest price in {item.category} is {item.AvgPrice}");
            //}
            #endregion

            #endregion

            #region LINQ - Ordering Operators

            #region 1.Sort a list of products by name
            //var result = ProductList.OrderBy(p => p.ProductName);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 2.Uses a custom comparer to do a case-insensitive sort of the words in an array.
            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = words.OrderBy(w => w, new CustomComparer());
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 3.Sort a list of products by units in stock from highest to lowest.
            //var result = ProductList.OrderByDescending(p => p.UnitsInStock);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 4.Sort a list of digits, first by length of their name, then alphabetically by the name itself.
            //string[] Digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Digits.OrderBy(d => d.Length).ThenBy(d => d);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 5.Sort first by-word length, then by a case-insensitive sort of the words in an array.
            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = words.OrderBy(w => w.Length).ThenBy(w => w, new CustomComparer());

            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 6.Sort a list of products, first by category, then by unit price, from highest to lowest.
            //var result = ProductList.OrderBy(p => p.Category).ThenByDescending(p => p.UnitPrice);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion

            #region 7.Sort first by-word length, then by a case-insensitive descending sort of the words in an array.
            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result = words.OrderBy(w => w.Length).ThenByDescending(w => w, new CustomComparer());
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 8.Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.
            //string[] Digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            //var result = Digits.Where(w => w[1] == 'i').Reverse();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #endregion


            #region LINQ – Transformation Operators

            #region 1.Return a sequence of just the names of a list of products.
            //var result = ProductList.Select(p => p.ProductName);
            //foreach (var item in result)
            //    {
            //        Console.WriteLine(item);
            //}



            #endregion

            #region 2.Produce a sequence of the uppercase and lowercase versions of each word in the original array(Anonymous Types).
            //string[] words = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var result = words.Select(w => new
            //{
            //    UpperCase = w.ToUpper(),
            //    LowerCase = w.ToLower()
            //});
            //foreach(var word in result)
            //{
            //    Console.WriteLine(word);
            //}

            #endregion
            #region 3.Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the resulting type.
            //var result = ProductList.Select(p => new 
            //{ 
            //    p.ProductName,
            //    p.UnitsInStock,
            //    Price= p.UnitPrice

            //});

            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 4.Determine if the value of int in an array match their position in the array.
            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = Arr.Select((n, i) => new
            //{
            //    Number = n,
            //    index = i == n ? "true" : "false",
            //});

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"Number: {item.Number}, PositionMatch: {item.index}");
            //}

            #endregion

            #region 5.Returns all pairs of numbers from both arrays such that the number from numbersA is less than the number from numbersB.
            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numberB = { 1, 3, 5, 7, 8 };
            //// where a < b

            //var result = from a in numbersA
            //             from b in numberB
            //             where a < b
            //             select new { NumberA = a,NumberB = b };
            //foreach (var item in result) Console.WriteLine(item);


            #endregion

            #region 6.Select all orders where the order total is less than 500.00.
            //var result = CustomerList.SelectMany(o => o.Orders).Where(o => o.Total < 500m);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 7.Select all orders where the order was made in 1998 or later.

            //var result = CustomerList.SelectMany(o => o.Orders).Where(o => o.OrderDate.Year >= 1998);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion


            #region LINQ – Set Operators

            #region 1.Find the unique Category names from Product List
            //var result = ProductList.Select(p => p.Category).Distinct();
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}



            #endregion

            #region 2.Produce a Sequence containing the unique first letter from both product and customer names.
            //var result = ProductList.Select(p => p.ProductName[0]).Union(CustomerList.Select(c => c.CustomerName[0]));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);

            //}


            #endregion

            #region 3.Create one sequence that contains the common first letter from both product and customer names.

            //var result = ProductList.Select(p => p.ProductName[0]).Intersect(CustomerList.Select(c => c.CustomerName[0]));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #region 4.Create one sequence that contains the first letters of product names that are not also first letters of customer names.

            //var result = ProductList.Select(p => p.ProductName[0]).Except(CustomerList.Select(c => c.CustomerName[0]));

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}



            #endregion
            #region 5.Create one sequence that contains the last Three Characters in each name of all customers and products, including any duplicates
            //var result = ProductList.Select(p=> p.ProductName[^3..]).Concat(CustomerList.Select(c=> c.CustomerName[^3..]));

            //foreach(var item in result ) Console.WriteLine(item);


            #endregion

            #endregion

            #region LINQ – Partitioning Operators

            #region 1.Get the first 3 orders from customers in Washington

            //var result = CustomerList.Where(c => c.Region == "WA").SelectMany(o => o.Orders).Take(3);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 2.Get all but the first 2 orders from customers in Washington.
            //var result = CustomerList.Where(c => c.Region == "WA").SelectMany(o => o.Orders).Skip(2);

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 3.Return elements starting from the beginning of the array until a number is hit that is less than its position in the array.

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.TakeWhile((n, i) => n > i);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 4.Get the elements of the array starting from the first element divisible by 3.

            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile(n => n % 3 != 0);
            //foreach(var item in result)
            //{
            //    Console.WriteLine(item);
            //}

            #endregion

            #region 5.Get the elements of the array starting from the first element less than its position.
            //int[] numbers = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result = numbers.SkipWhile((n,i) => n > i);
            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}
            #endregion

            #endregion


            #region LINQ – Quantifiers Operators

            #region 1.Determine if any of the words in dictionary_english.txt(Read dictionary_english.txt into Array of String First) contain the substring 'ei'.
            //var result = File.ReadAllLines("dictionary_english.txt").Any(w => w.Contains("ei"));
            //Console.WriteLine(result);


            #endregion

            #region 2.Return a grouped list of products only for categories that have at least one product that is out of stock.

            //var result = ProductList.GroupBy(c => c.Category).Where(c => c.Any(p => p.UnitsInStock == 0)).Select(p => p);

            //foreach(var i in result)
            //{
            //    Console.WriteLine(i.Key);
            //    foreach (var p in i)
            //    {
            //        Console.WriteLine(p);
            //    }
            //}


            #endregion

            #region 3.Return a grouped list of products only for categories that have all of their products in stock.
            //var result = ProductList.GroupBy(c => c.Category).Where(c => c.All(p => p.UnitsInStock > 0)).Select(p => p);

            //foreach (var i in result)
            //{
            //    Console.WriteLine(i.Key);
            //    foreach (var p in i)
            //    {
            //        Console.WriteLine(p);
            //    }
            //}


            #endregion

            #endregion

            #region LINQ – Grouping Operators

            #region 1.Use group by to partition a list of numbers by their remainder when divided by 5
            //List<int> numbers = new List<int> { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };
            //var result = numbers.GroupBy(n => n % 5);

            //foreach (var group in result)
            //{
            //    Console.WriteLine($"Numbers with a remainder of {group.Key} when divided by 5:");
            //    foreach (var number in group)
            //    {
            //        Console.WriteLine(number);
            //    }
            //}


            #endregion

            #region 2.Uses group by to partition a list of words by their first letter(Use dictionary_english.txt for Input).

            //var words = File.ReadAllLines("dictionary_english.txt");

            //var result = words.GroupBy(W => W[0]);

            //foreach(var i in result)
            //{
            //    Console.WriteLine(i.Key);
            //    foreach(var w in i)
            //    {
            //        Console.WriteLine(w);
            //    }
            //}

            #endregion

            #region 3.Consider this Array as an Input
            //string[] Arr3 = { "from", "salt", "earn", " last", "near", "form" };

            //var result = Arr3.GroupBy(w => w.Trim(), new EqualityComparer());

            //foreach(var word in result)
            //{
            //    foreach(var w in word)
            //    {
            //        Console.WriteLine(w);
            //    }
            //}
            #endregion

            #endregion
        }
    }
}
