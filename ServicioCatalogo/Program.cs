var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Simulamos stock de productos con inventario real
var productos = new Dictionary<int, Producto>
{
    { 10, new Producto(800.00m, 5) }, // Pizza Muzarella
    { 20, new Producto(1200.00m, 2) } // Pizza Fugazzeta (solo 2 unidades para prueba)
};

// Endpoint GET modificado para devolver también el stock
app.MapGet("/api/productos/{id}", (int id) =>
{
    if (productos.TryGetValue(id, out var producto))
    {
        return Results.Ok(new 
        { 
            ProductoId = id, 
            Precio = producto.Precio,
            Stock = producto.Stock 
        });
    }
    return Results.NotFound(new { Mensaje = "Producto sin stock o inexistente" });
});

// Nuevo Endpoint para descontar stock
app.MapPost("/api/productos/{id}/descontar", (int id) =>
{
    if (!productos.TryGetValue(id, out var producto))
        return Results.NotFound(new { Mensaje = "Producto inexistente" });

    if (producto.Stock <= 0)
        return Results.BadRequest(new { Mensaje = "No hay stock" });

    // Restamos una unidad
    productos[id] = producto with { Stock = producto.Stock - 1 };

    return Results.Ok(new 
    { 
        Estado = "Stock actualizado", 
        ProductoId = id, 
        StockRestante = productos[id].Stock 
    });
});

app.Run("http://localhost:5002");

public record Producto(decimal Precio, int Stock);