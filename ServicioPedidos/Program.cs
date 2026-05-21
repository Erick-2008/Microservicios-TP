var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();

var app = builder.Build();

app.MapPost("/api/checkout", async (CompraRequest pedido, HttpClient client) =>
{
    try
    {
        // 1. Verificar producto y stock
        var responseCatalogo = await client.GetAsync($"http://localhost:5002/api/productos/{pedido.ProductoId}");
        if (!responseCatalogo.IsSuccessStatusCode)
            return Results.BadRequest(new { Error = "El producto no existe en el catálogo." });

        var producto = await responseCatalogo.Content.ReadFromJsonAsync<ProductoResponse>();

        if (producto is null)
            return Results.BadRequest(new { Error = "Error al obtener información del producto." });

        if (producto.Stock <= 0)
            return Results.BadRequest(new { Error = "Producto sin stock disponible." });

        // 2. Reservar stock (descontar)
        var responseDescontar = await client.PostAsync($"http://localhost:5002/api/productos/{pedido.ProductoId}/descontar", null);
        if (!responseDescontar.IsSuccessStatusCode)
            return Results.BadRequest(new { Error = "No se pudo reservar el stock del producto." });

        // 3. Cobrar al usuario
        var montoRequest = new { Monto = producto.Precio };
        var responseDebitar = await client.PostAsJsonAsync($"http://localhost:5001/api/usuarios/{pedido.UsuarioId}/debitar", montoRequest);

        if (!responseDebitar.IsSuccessStatusCode)
        {
            // Stock ya descontado pero no se cobró
            return Results.Json(new 
            {
                Estado = "Error Inconsistente",
                Motivo = "El stock fue reservado pero no se pudo cobrar al usuario. Contacte al administrador."
            }, statusCode: 500);
        }

        return Results.Ok(new 
        {
            Estado = "Aprobado",
            Mensaje = $"Compra exitosa. Se debitaron ${producto.Precio} de la cuenta del usuario {pedido.UsuarioId}."
        });
    }
    catch (HttpRequestException ex)
    {
        // Si algún servicio está caído
        return Results.Json(new 
        {
            Estado = "Error 503 (Service Unavailable)",
            Motivo = "Uno de los microservicios internos no responde. Intente más tarde.",
            DetalleTecnico = ex.Message
        }, statusCode: 503);
    }
});

app.Run("http://localhost:5003");

public record CompraRequest(int UsuarioId, int ProductoId);
public record ProductoResponse(int ProductoId, decimal Precio, int Stock);