using P02_SalesDatabase.Models;

namespace P02_SalesDatabase.Data;

public static class Seeder
{
    public static void Seed(SalesContext context)
    {
        if (context.Sales.Any())
        {
            return;
        }

        var random = new Random();

        string[] productNames = { "Laptop", "Mouse", "Keyboard", "Monitor", "Headset", "Webcam" };
        string[] customerNames = { "Ahmed", "Mona", "Omar", "Sara", "Youssef", "Nour" };
        string[] storeNames = { "Cairo Store", "Giza Store", "Alex Store" };

        var products = productNames.Select(name => new Product
        {
            Name = name,
            Quantity = random.Next(1, 100),
            Price = random.Next(100, 20000)
        }).ToList();

        var customers = customerNames.Select(name => new Customer
        {
            Name = name,
            Email = $"{name.ToLower()}{random.Next(10, 99)}@example.com",
            // أرقام وهمية للتجربة بس
            CreditCardNumber = $"0000-0000-0000-{random.Next(0, 10000):D4}"
        }).ToList();

        var stores = storeNames.Select(name => new Store { Name = name }).ToList();

        for (var i = 0; i < 30; i++)
        {
            context.Sales.Add(new Sale
            {
                Date = DateTime.Today.AddDays(-random.Next(1, 365)),
                Product = products[random.Next(products.Count)],
                Customer = customers[random.Next(customers.Count)],
                Store = stores[random.Next(stores.Count)]
            });
        }

        context.SaveChanges();
    }
}
