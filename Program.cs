using Npgsql;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

var connString = Environment.GetEnvironmentVariable("DATABASE_URL")
    ?? "Host=db;Port=5432;Database=app;Username=postgres;Password=1234";

await using (var conn = new NpgsqlConnection(connString))
{
    await conn.OpenAsync();
    await using var cmd = new NpgsqlCommand("""
        CREATE TABLE IF NOT EXISTS orders (
            id SERIAL PRIMARY KEY,
            product VARCHAR(150) NOT NULL,
            amount NUMERIC(10, 2) NOT NULL
        );
    """, conn);
    await cmd.ExecuteNonQueryAsync();
    Console.WriteLine("[APP] Подключение к PostgreSQL успешно. Таблица orders инициализирована.");
}

app.MapGet("/", () => Results.Ok(new { version = "v2.0", status = "OK", message = "Order Service обновлён до версии 2.0!" }));

app.MapPost("/orders", async (OrderDto dto) =>
{
    await using var conn = new NpgsqlConnection(connString);
    await conn.OpenAsync();
    await using var cmd = new NpgsqlCommand(
        "INSERT INTO orders (product, amount) VALUES (@p, @a) RETURNING id, product, amount;", conn);
    cmd.Parameters.AddWithValue("p", dto.Product);
    cmd.Parameters.AddWithValue("a", dto.Amount);

    await using var reader = await cmd.ExecuteReaderAsync();
    await reader.ReadAsync();
    var created = new { id = reader.GetInt32(0), product = reader.GetString(1), amount = reader.GetDecimal(2) };
    Console.WriteLine($"[APP] Создан заказ #{created.id}: {created.product} ({created.amount} руб.)");
    return Results.Ok(created);
});

app.MapGet("/orders", async () =>
{
    var list = new List<object>();
    await using var conn = new NpgsqlConnection(connString);
    await conn.OpenAsync();
    await using var cmd = new NpgsqlCommand("SELECT id, product, amount FROM orders ORDER BY id;", conn);
    await using var reader = await cmd.ExecuteReaderAsync();
    while (await reader.ReadAsync())
    {
        list.Add(new { id = reader.GetInt32(0), product = reader.GetString(1), amount = reader.GetDecimal(2) });
    }
    Console.WriteLine($"[APP] Получен список заказов. Количество записей в БД: {list.Count}");
    return Results.Ok(list);
});

app.Run();

record OrderDto(string Product, decimal Amount);
