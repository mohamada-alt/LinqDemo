using System;
using System.ComponentModel.DataAnnotations;
using System.Diagnostics;
using System.Threading;
using Demo01;
using Demo01.Data;
using static System.Runtime.InteropServices.JavaScript.JSType;
using static Demo01.ListGenerator;
namespace LinqDemo
{
    internal class Program
    {
        //public static IEnumerable<object> OrderList { get; private set; }

        //public static void Print(dynamic x)
        //{
        //    Console.WriteLine(x);
        //}
        //public static void Print(object x)
        //{
        //    Console.WriteLine(x);
        //}
        static void Main(string[] args)
        {
            #region Implicitly Typed Local Variable [Var , Dynamic]
            #region Var => Compile Time
            // Compiler will detect data type based on initial value at compilation time
            // Must be Initialized
            // Can not initialize with null
            // Can not change the datatype after initialization
            //var x = "Ahmed";

            //x = "Ali";
            #endregion

            #region Dynamic
            // Compiler will detect data type based on last value at run time
            // may be Initialized
            // Can be initialized with null
            // Can change the datatype after initialization

            //dynamic x = 10;

            //x = "Ahmed";
            #endregion
            #endregion

            #region Extension Method
            //int x = 123456;

            //int result  = IntExtensions.Reverse(x);
            //int result  = x.Reverse();

            //Console.WriteLine(result);
            #endregion

            #region Anonymous Type
            //var person = new { Id = 1, Name = "Test", Age = 10 };

            //var person2 = new { Id = 2, Name = "Test2", Age = 20 };
            // Compiler will always generate same anonymous type as long as :
            // Same Number Of Properties
            // Same Name Of Properties (Case Sensitive)
            // Same Order
            //Console.WriteLine(person.GetType().Name);
            //Console.WriteLine(person2.GetType().Name);

            // person2.Age = 10; // Invalid as it read-only

            //var person3 = person2 with { Name = "Ahmed" };

            //Console.WriteLine(person2);
            //Console.WriteLine(person3);
            #endregion

            #region Linq Syntax
            //List<int> numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            #region Fluent Syntax
            // as Static Method
            // 1.1 Call "LINQ Operators" as Static Method
            //var oddNumbers = Enumerable.Where(numbers, x => x % 2 == 1);

            // 1.2 Call "LINQ Operators" As Extension Method[Recommended]
            //var oddNumbers = numbers.Where(x => x % 2 == 1);

            //foreach (var number in oddNumbers)
            //    Console.WriteLine(number);
            #endregion

            #region Query Syntax
            // select *
            // from numbers
            // where x % 2 == 1

            //var oddNumbers = from number in numbers
            //                 where number % 2 == 1
            //                 select number;

            //foreach (var number in oddNumbers)
            //    Console.WriteLine(number);
            #endregion
            #endregion

            #region LINQ Execution Ways
            // List<int> numbers = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10];
            #region Deferred Execution

            //var query = numbers.Where(x => x % 2 == 0);

            //numbers.AddRange(new int[] { 11, 12, 13, 14, 15, 16, 17, 18 , 19 , 20 });

            //foreach ( var number in query)
            //    Console.WriteLine(number);
            #endregion

            #region Immediate Execution
            //var query = numbers.Where(x => x % 2 == 0).ToList();

            //numbers.AddRange(new int[] { 11, 12, 13, 14, 15, 16, 17, 18, 19, 20 });

            //foreach (var number in query)
            //    Console.WriteLine(number);
            #endregion
            #endregion

            #region Data Setup
            //Console.WriteLine(ProductList[0]);
            //Console.WriteLine(CustomerList[0]);
            #endregion

            #region Filteration (Restrictions) Operators [Where]
            //var result = ProductList.Where(product => product.UnitsInStock == 0);

            //var result = from product in ProductList
            //         where product.UnitsInStock == 0
            //         select product;

            //var result = ProductList.Where(product => product.UnitsInStock > 0 && product.Category == "Meat/Poultry");

            //result = from product in ProductList
            //             where product.UnitsInStock > 0 && product.Category == "Meat/Poultry"
            //             select product;

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            // Indexed Where
            // Indexed Where Is Valid Only In Fluent Syntax , can not be written using query syntax
            //var result = ProductList.Where((product, index) => index < 10 && product.UnitsInStock == 0);

            //foreach (var unit in result)
            //    Console.WriteLine(unit);

            #endregion

            #region Transformation (Projection) Operators [Select , Select Many]
            //var result = ProductList.Select(product => product.ProductName);

            //result = from product in ProductList
            //         select product.ProductName;

            //foreach (var item in result) 
            //    Console.WriteLine(item);

            //var customerOrders = CustomerList.SelectMany(customer => customer.Orders);

            //customerOrders = from customer in CustomerList
            //                 from order in customer.Orders
            //                 select order;


            //foreach (var customer in customerOrders)
            //    Console.WriteLine(customer);

            //var result = ProductList.Select(product => new Product { ProductID = product.ProductID, ProductName = product.ProductName });
            //var result = ProductList.Select(product => new { Id = product.ProductID, Name = product.ProductName }); 
            //.Where(x => x.Name.StartsWith('S'));


            //result = from product in ProductList
            //         select new { Id = product.ProductID, Name = product.ProductName };

            //foreach (var item in result) 
            //    Console.WriteLine(item);

            //var discountedList = ProductList.Where(product => product.UnitsInStock > 0)
            //                                .Select(product => new
            //                                {
            //                                    Id = product.ProductID,
            //                                    Name = product.ProductName,
            //                                    NewPrice = product.UnitPrice - (product.UnitPrice * 0.1M)
            //                                });

            //discountedList = from product in ProductList
            //                 where product.UnitsInStock > 0
            //                 select new
            //                 {
            //                     Id = product.ProductID,
            //                     Name = product.ProductName,
            //                     NewPrice = product.UnitPrice - (product.UnitPrice * 0.1M)
            //                 };

            //foreach (var discounted in discountedList)
            //    Console.WriteLine(discounted);

            // Indexed Select
            //var result = ProductList.Where(product => product.UnitsInStock > 0)
            //                        .Select((product, index) => new
            //                        {
            //                            Index  =index,
            //                            Name = product.ProductName
            //                        });

            //foreach (var item in result) 
            //    Console.WriteLine(item);
            #endregion

            #region Ordering Operators
            //var result = ProductList.OrderBy(product => product.UnitPrice);

            //result = from product in ProductList
            //         orderby product.UnitPrice
            //         select product;

            //var result = ProductList.OrderByDescending(product => product.UnitPrice);

            //result = from product in ProductList
            //         orderby product.UnitPrice descending
            //         select product;

            //var result = ProductList.OrderBy(product => product.UnitsInStock).ThenByDescending(product => product.UnitPrice);

            //result = from product in ProductList
            //         orderby product.UnitsInStock, product.UnitPrice descending
            //         select product;

            // Reverse

            //var result = ProductList.Where(product => product.UnitsInStock == 0).Reverse();

            //foreach (var item in result) 
            //    Console.WriteLine(item);
            #endregion



            #region Assignment_1

            #region LINQ – Transformation Operators
            // Q1: Get All Product Names
            //var result = ProductList.Select(product => product.ProductName);

            //result = from product in ProductList
            //         select product.ProductName;

            //foreach (var item in result)
            //    Console.WriteLine(item);

            // Q2: 

            //var result2 = from product in result
            //              select new { Upper = product.ToUpper(), Lower = product.ToLower() };

            //foreach (var item in result2)
            //    Console.WriteLine(item);


            // Q3:

            //int[] numbersA = { 0, 2, 4, 5, 6, 8, 9 };
            //int[] numbersB = { 1, 3, 5, 7, 8 };

            //var result3 = from NumberA in numbersA
            //              from NumberB in numbersB
            //              where NumberA < NumberB
            //              select new { NumberA, NumberB };
            //foreach (var item in result3)
            //    Console.WriteLine(item);


            //Q4:

            //var result = Orderlist
            //.Where(order => order.Total < 500.00m)
            //.Select(order => order);


            //Q5:

            //int[] Arr = { 5, 4, 1, 3, 9, 8, 6, 7, 2, 0 };

            //var result5 = Arr
            //    .Select((value, index) => new { value, index, match = (value == index) });

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"{item.value}: {item.match}");
            //} 
            #endregion

            #region LINQ - Restriction Operators><

            // Q1: Get All Products That Are In Stock
            //var result = ProductList
            //    .Where(product => product.UnitsInStock > 0)
            //    .Select(product => product);
            //foreach (var item in result)
            //    Console.WriteLine(item);

            // Q2: Find all products that are in stock and cost more than 3.00 per unit.

            //var result2 = ProductList
            //  .Where(product => product.UnitsInStock > 3)
            //  .Select(product => product);
            //foreach (var item in result2)
            //    Console.WriteLine(item);

            // Q3:Returns Numbers whose Position is Match their value 

            //int[] Arr = { 3, 4, 2, 0, 1, 5, 6 };
            //var result3 = Arr
            //    .Select((value, index) => new { value, index, match = (value == index) })
            //    .Where(x => x.match == true);
            //foreach (var item in result3)
            //    Console.WriteLine($"{item.value}: {item.match}");

            // Q4: Produce a sequence containing some properties of Products, including UnitPrice which is renamed to Price in the result


            //var result = from p in ProductList
            //             select new
            //             {
            //                 p.ProductID,
            //                 p.ProductName,
            //                 Price = p.UnitPrice
            //             };

            //foreach (var item in result)
            //{
            //    Console.WriteLine($"ID: {item.ProductID}, Name: {item.ProductName}, Price: {item.Price}");
            //}

            //Q5: Select all orders where the order was made in 1998 or later.

            //var result = from order in OrderList
            //             where order.OrderDate.Year >= 1998
            //             select order;

            //foreach (var item in result)
            //{
            //    Console.WriteLine(item);
            //}




            #endregion

            #region LINQ - Ordering Operators

            //Q1:Sort a list of products by name

            //var result1 = from product in ProductList
            //              orderby product.ProductName
            //              select product;

            //foreach (var item in result1)
            //{
            //    Console.WriteLine(item);
            //}


            //Q1: Sort a list of products by units in stock from highest to lowest.

            //var result2 = from product in ProductList
            //              orderby product.UnitPrice descending
            //              select product;

            //foreach (var item in result2)
            //{
            //    Console.WriteLine(item);
            //}


            //Q3: Sort a list of digits, first by length of their name, and then alphabetically by the name itself.

            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};

            //var result = Arr
            //             .OrderBy(name => name.Length)     
            //             .ThenBy(name => name);             

            //foreach (var name in result)
            //{
            //    Console.WriteLine(name);
            //}


            //Q4: Sort a list of products, first by category, and then by unit price, from highest to lowest.

            //var result4 = from product in ProductList
            //              orderby product.ProductName,product.UnitPrice descending
            //              select product;

            //foreach (var item in result4)
            //{
            //    Console.WriteLine(item);
            //}


            //Q5: . Sort first by-word length and then by a case-insensitive descending sort of the words in an  array.

            //string[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };

            //var result5 = from element in Arr
            //              orderby element.Length, element.ToLower() descending
            //              select element;

            //foreach (var item in result5)
            //{
            //    Console.WriteLine(item);
            //}

            //Q6: Create a list of all digits in the array whose second letter is 'i' that is reversed from the order in the original array.

            //string[] Arr = {"zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"};


            //var result6 = (from element in Arr
            //               where element[1] == 'i'
            //               select element).Reverse();

            //foreach (var item in result6)
            //{
            //    Console.WriteLine(item);
            //}


            #endregion


            #endregion
        }
    }
}
