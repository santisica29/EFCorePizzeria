using EFCorePizzeria.Data;
using EFCorePizzeria.Models;

using PizzeriaContext context = new PizzeriaContext();

// returns first find or null
var veggieSpecial = context.Products
                    .Where(p => p.Name == "Veggie Special Pizza")
                    .FirstOrDefault();

// checks if the obj is product AND NOT NULL
if (veggieSpecial is not null)
    context.Remove(veggieSpecial);


context.SaveChanges();
//var products = context.Products
//                   .Where(p => p.Price > 10.00M)
//                   .OrderBy(p => p.Name);
// equivalent

var products = from product in context.Products
               where product.Price > 10.00M
               orderby product.Name
               select product;

foreach (var p in products)
{
    Console.WriteLine($"Id: {p.Id}");
    Console.WriteLine( p.Name );
    Console.WriteLine(p.Price);
    Console.WriteLine(new string('-', 20));
}