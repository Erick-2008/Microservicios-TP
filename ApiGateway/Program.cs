var builder = WebApplication.CreateBuilder(args);
builder.Services.AddHttpClient();
var app = builder.Build();

// Catálogo
app.MapGet("/catalogo/{id}", async (int id, HttpClient client) =>
{
    var response = await client.GetAsync($"http://localhost:5002/api/productos/{id}");
    var content = await response.Content.ReadAsStringAsync();
    return Results.Content(content, "application/json", statusCode: (int)response.StatusCode);
});

// Usuarios (saldo)
app.MapGet("/usuarios/{id}", async (int id, HttpClient client) =>
{
    var response = await client.GetAsync($"http://localhost:5001/api/usuarios/{id}/saldo");
    var content = await response.Content.ReadAsStringAsync();
    return Results.Content(content, "application/json", statusCode: (int)response.StatusCode);
});

// Forward del Checkout
app.MapPost("/checkout", async (HttpContext ctx, HttpClient client) =>
{
    var body = await new StreamReader(ctx.Request.Body).ReadToEndAsync();

    var response = await client.PostAsync("http://localhost:5003/api/checkout",
        new StringContent(body, System.Text.Encoding.UTF8, "application/json"));

    var responseBody = await response.Content.ReadAsStringAsync();
    return Results.Content(responseBody, "application/json", statusCode: (int)response.StatusCode);
});

app.Run("http://localhost:5000");