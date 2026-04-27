using LinqTraining.Data;
using LinqTraining.Models;
class Program
{
    static void Main(string[] args)
    {
        List<Order> orders = SampleData.GetOrders();
        List<Book> books = SampleData.GetBooks();

        // 1. Pedidos del ultimo mes agrupados por estado
        var ordersByMonthAndState = orders
            .Where(o => o.Date >= DateTime.Now.AddMonths(-1))
            .GroupBy(o => new { o.Status, o.Date.Month })
            .Select(g => new 
            { 
                Status = g.Key.Status, 
                Month = g.Key.Month, 
                Count = g.Count() 
            });
        // 2. Top 5 libros mas vendidos por genero 
        var top5BooksByGenre = books
            .GroupBy(b => b.Genre)
            .Select(g => new 
            { 
                Genre = g.Key,
                TopBooks = g.OrderByDescending(b => b.UnitsSold).Take(5) 
            })
            .ToList();
        // 3. Busqueda de titulo de libro por nombre parcial
        string partialTitle = "partialTitle"; 
        var bookSearchResults = books
            .Where(b => b.Title.Contains(partialTitle, StringComparison.OrdinalIgnoreCase))
            .ToList();
        // 4. Top 3 clientes que más compraron
        var top3CustomersByPurchase = orders
            .GroupBy(o => o.CustomerName)
            .OrderByDescending(g => g.Sum(o => o.Amount))
            .Take(3)
            .Select(g => new 
            { 
                CustomerName = g.Key,
                TotalSpent = g.Sum(o => o.Amount) 
            })
            .ToList();
        // 5. Clientes con ningun pedido completado 
        var customersWithNoCompletedOrders = orders
            .Where(o => o.Status != "Completed")
            .GroupBy(o => o.CustomerName)
            .Select(g => new { CustomerName = g.Key })
            .ToList();

        // resultados en consola
        Console.WriteLine("Pedidos del ultimo mes agrupados por estado:");
        foreach (var order in ordersByMonthAndState)
        {
            Console.WriteLine($"Estado: {order.Status}, Mes: {order.Month}, Cantidad: {order.Count}");
        }
        Console.WriteLine("Top 5 libros más vendidos por genero:");
        foreach (var genreGroup in top5BooksByGenre)
        {
            Console.WriteLine($"Genero: {genreGroup.Genre}");
            foreach (var book in genreGroup.TopBooks)
            {
                Console.WriteLine($"Titulo: {book.Title}, Ventas: {book.UnitsSold}");
            }
        }
        Console.WriteLine("Busqueda de titulo de libro por nombre parcial:");
        foreach (var book in bookSearchResults)
        {
            Console.WriteLine($"Título: {book.Title}");
        }
        Console.WriteLine("Top 3 clientes que mas compraron:");
        foreach (var customer in top3CustomersByPurchase)
        {
            Console.WriteLine($"Cliente: {customer.CustomerName}, Total Gastado: ${customer.TotalSpent}");
        }
        Console.WriteLine("Clientes con ningun pedido completado:");
        foreach (var customer in customersWithNoCompletedOrders)
        {
            Console.WriteLine($"Cliente: {customer.CustomerName}");
        }
    }
}