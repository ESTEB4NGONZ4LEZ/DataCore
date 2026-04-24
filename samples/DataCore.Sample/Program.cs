using System;
using System.IO;
using System.Threading.Tasks;
using DataCore;
using DataCore.Sample.Entities;
using DataCore.Sample.Providers;
using Microsoft.Data.Sqlite;

await RunAsync();

static async Task RunAsync()
{
    var dbPath = Path.Combine(Path.GetTempPath(), "datacore_sample.db");
    if (File.Exists(dbPath)) File.Delete(dbPath);

    var connStr = $"Data Source={dbPath}";

    using (var setup = new SqliteConnection(connStr))
    {
        setup.Open();
        var cmd = setup.CreateCommand();
        cmd.CommandText = @"
            CREATE TABLE Orders (
                OrderId       INTEGER PRIMARY KEY AUTOINCREMENT,
                customer_name TEXT    NOT NULL,
                Total         REAL    NOT NULL
            );
            CREATE TABLE Categories (
                category_code TEXT PRIMARY KEY,
                Description   TEXT NOT NULL
            );";
        cmd.ExecuteNonQuery();
    }

    var session = new DataSession(new DataSessionOptions
    {
        Provider          = new SqliteProvider(),
        ConnectionFactory = new SqliteConnectionFactory(connStr)
    });

    // Insertar datos iniciales
    await session.InsertAsync(new Order { CustomerName = "Juan Pérez", Total = 150.75m });
    await session.InsertAsync(new Order { CustomerName = "Ana Gómez",  Total = 320.00m });
    await session.InsertAsync(new Order { CustomerName = "Carlos López", Total = 80.00m });
    await session.InsertAsync(new Category { CategoryCode = "ELEC", Description = "Electrónica" });
    await session.InsertAsync(new Category { CategoryCode = "ROPA", Description = "Ropa" });

    // --- QueryAsync — listado con SQL directo ---
    Console.WriteLine("=== QueryAsync — todos los orders ===");
    var orders = await session.QueryAsync<Order>("SELECT * FROM Orders");
    foreach (var o in orders)
        Console.WriteLine($"  OrderId={o.OrderId} | {o.CustomerName} | ${o.Total}");

    // --- QueryAsync con parámetros ---
    Console.WriteLine("\n=== QueryAsync — orders con Total > 100 ===");
    var filtered = await session.QueryAsync<Order>(
        "SELECT * FROM Orders WHERE Total > @min",
        new { min = 100 });
    foreach (var o in filtered)
        Console.WriteLine($"  OrderId={o.OrderId} | {o.CustomerName} | ${o.Total}");

    // --- QuerySingleOrDefaultAsync ---
    Console.WriteLine("\n=== QuerySingleOrDefaultAsync — order por id ===");
    var single = await session.QuerySingleOrDefaultAsync<Order>(
        "SELECT * FROM Orders WHERE OrderId = @id",
        new { id = 2 });
    Console.WriteLine(single != null
        ? $"  Encontrado: {single.CustomerName} | ${single.Total}"
        : "  No encontrado.");

    // --- QuerySingleOrDefaultAsync — id inexistente ---
    Console.WriteLine("\n=== QuerySingleOrDefaultAsync — id inexistente ===");
    var notFound = await session.QuerySingleOrDefaultAsync<Order>(
        "SELECT * FROM Orders WHERE OrderId = @id",
        new { id = 999 });
    Console.WriteLine(notFound != null ? "  Encontrado." : "  No encontrado (null).");

    // --- Lectura + escritura en la misma transacción ---
    Console.WriteLine("\n=== Transacción: QueryAsync + UpdateAsync juntos ===");
    using (var tx = await session.BeginTransactionAsync())
    {
        var order = await tx.QuerySingleOrDefaultAsync<Order>(
            "SELECT * FROM Orders WHERE OrderId = @id",
            new { id = 1 });

        Console.WriteLine($"  Antes: {order.CustomerName} | ${order.Total}");

        order.Total += 100;
        await tx.UpdateAsync(order);
        await tx.CommitAsync();

        Console.WriteLine($"  Después del commit: Total actualizado a ${order.Total}");
    }

    var updated = await session.QuerySingleOrDefaultAsync<Order>(
        "SELECT * FROM Orders WHERE OrderId = @id", new { id = 1 });
    Console.WriteLine($"  Verificado en BD: ${updated.Total}");

    // --- Rollback afecta tanto lectura como escritura ---
    Console.WriteLine("\n=== Rollback: escritura dentro de transacción no persiste ===");
    try
    {
        using (var tx = await session.BeginTransactionAsync())
        {
            await tx.InsertAsync(new Order { CustomerName = "NUNCA SE GUARDA", Total = 999m });
            throw new Exception("Error simulado.");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"  Excepción: {ex.Message} → rollback ejecutado.");
    }

    var finalOrders = await session.QueryAsync<Order>("SELECT * FROM Orders");
    Console.WriteLine("\n=== Orders finales en BD ===");
    foreach (var o in finalOrders)
        Console.WriteLine($"  OrderId={o.OrderId} | {o.CustomerName} | ${o.Total}");
}
