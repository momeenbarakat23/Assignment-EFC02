using EventHubApp.Data;

using var context = new AppDbContext();

context.Database.EnsureCreated();

Console.WriteLine("Database Created Successfully 🚀");
Console.ReadLine();
