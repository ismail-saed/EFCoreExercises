using Microsoft.EntityFrameworkCore;
using P02_SalesDatabase.Data;
using P02_SalesDatabase.Models;

using var context = new SalesContext();
context.Database.Migrate();
Seeder.Seed(context);

Console.WriteLine($"Sales in database: {context.Sales.Count()}");

// اختبار الـ default: بيشتغل بعد ما migration رقم 3 تتطبق
if (context.Database.GetAppliedMigrations().Any(m => m.EndsWith("_SalesAddDateDefault")))
{
    var sale = new Sale
    {
        // من غير Date علشان الداتابيز هي اللي تحطه
        ProductId = context.Products.First().ProductId,
        CustomerId = context.Customers.First().CustomerId,
        StoreId = context.Stores.First().StoreId
    };

    context.Sales.Add(sale);
    context.SaveChanges();

    Console.WriteLine($"Sale #{sale.SaleId} date from database: {sale.Date}");
}
