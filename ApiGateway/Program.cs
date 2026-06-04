var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
var app = builder.Build();

// El cliente externo solo le pega al puerto 5000
app.MapMapWithGateway("/catalogo/{id}", "http://localhost:5002/api/productos/{id}");
app.MapMapWithGateway("/usuarios/{id}", "http://localhost:5001/api/usuarios/{id}/saldo");

// Endpoint de Checkout
app.MapPost("/checkout", async (CompraRequest cuerpo, HttpClient client) =>
{
    Console.WriteLine($"[Gateway] Recibida compra → Usuario: {cuerpo.UsuarioId} | Producto: {cuerpo.ProductoId}");

    var res = await client.PostAsJsonAsync("http://localhost:5003/api/checkout", cuerpo);
    
    var content = await res.Content.ReadAsStringAsync();
    return Results.Content(content, "application/json", statusCode: (int)res.StatusCode);
});

app.Run("http://localhost:5000");

// Modelo
public record CompraRequest(int UsuarioId, int ProductoId);

// Extensión (MapWithGateway)
static class GatewayExtensions
{
    public static void MapMapWithGateway(this WebApplication app, string pattern, string targetUrl)
    {
        app.MapGet(pattern, async (int id, HttpClient client) =>
        {
            var url = targetUrl.Replace("{id}", id.ToString());
            var res = await client.GetAsync(url);

            if (!res.IsSuccessStatusCode)
                return Results.NotFound();

            var content = await res.Content.ReadFromJsonAsync<object>();
            return Results.Ok(content);
        });
    }
}