using System.Numerics;
using LINQ.DataSources;

namespace LINQ01
{
    class Program
    {
        static void Main(string[] args)
        {
            //Q01
            //var q1 = Source.ProductList.Where(p=>p.Category== "Seafood");
            //foreach (var p in q1)
            //{
            //    Console.WriteLine($"Product Name: { p.ProductName} ,Price: {p.UnitPrice}");
            //}


            //Q02
            //var q2 = Source.ProductList;
            //foreach (var item in q2)
            //{
            //    Console.WriteLine($"Product Name: {item.ProductName}");
            //}

            //Q03
            //var q3 = Source.ProductList.OrderBy(p => p.UnitPrice).Select(p => new{ p.ProductName, p.UnitPrice });
            //foreach (var p in q3)
            //{
            //    Console.WriteLine($"Product Name: {p.ProductName} ,Price: {p.UnitPrice}");
            //}

            //Q04
            //var q4=Source.ProductList.Where(p=>p.UnitPrice>=10 &&p.UnitPrice<=30);
            //foreach (var p in q4)
            //{
            //    Console.WriteLine(p);
            //}

            //Q05
            //var q5 = Source.ProductList.Where(p => p.UnitPrice > 0 && p.Category == "Condiments");
            //foreach (var item in q5)
            //{
            //    Console.WriteLine(item);
            //}

            //Q06
            //var q6 = Source.ProductList.Select(p => new
            //{
            //    Name = p.ProductName,
            //    Price=p.UnitPrice,
            //    StockStatus=p.UnitsInStock>0? "Available": "Out of Stock"
            //});
            //foreach (var p in q6)
            //{
            //    Console.WriteLine($"Product Name: {p.Name} ,Price: {p.Price} , Status: {p.StockStatus}");
            //}

            //Q07
            //var q7 = Source.ProductList;
            //for (int i = 1; i <= q7.Count; i++)
            //{
            //    Console.WriteLine($"{i}. {q7[i].ProductName}");
            //}

            //Q08
            //var q8=Source.ProductList.OrderBy(p=>p.Category).ThenByDescending(p=>p.UnitPrice);
            //foreach (var item in q8)
            //{
            //    Console.WriteLine(item);
            //}

            //Q09
            //var q9 = Source.ProductList.Where(p => p.Category == "Beverages").OrderByDescending(p => p.UnitsInStock);
            //foreach (var p in q9)
            //{
            //    Console.WriteLine($"Product Name: {p.ProductName} , Stock: {p.UnitsInStock}");
            //}

            //Q10
            //var q10 = from c in Source.CustomerList
            //          from o in c.Orders
            //          where o.OrderDate >= new DateTime(1997, 1, 1)
            //          select new
            //          {
            //              c.CustomerID,
            //              o.OrderDate
            //          };
            //foreach (var o in q10)
            //{
            //    Console.WriteLine($"ID: {o.CustomerID} , Date: {o.OrderDate}");
            //}


            //Q11
            //var q11 = Source.ProductList
            //   .Select((p, index) => new
            //   {
            //       Position = index + 1,
            //       p.ProductName
            //   });

            //foreach (var p in q11)
            //{
            //    Console.WriteLine($"{p.Position}. {p.ProductName}");
            //}


            //Q12
            //String[] Arr = { "aPPLE", "AbAcUs", "bRaNcH", "BlUeBeRrY", "ClOvEr", "cHeRry" };
            //var q12=Arr.OrderBy(x => x.Length).ThenBy(x => x, StringComparer.OrdinalIgnoreCase);
            //foreach (var x in q12)
            //{
            //    Console.WriteLine(x);
            //}


            //Q13
            string[] digits = { "zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine" };

            var q13 = digits.Where(d => d.Length > 1 && d[1] == 'i')
                            .Reverse();

            foreach (var d in q13)
            {
                Console.WriteLine(d);
            }

        }
    }
}