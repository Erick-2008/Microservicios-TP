var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

// Simulamos una base de datos de usuarios con su saldo
var usuarios = new Dictionary<int, decimal>
{
    { 1, 1500.00m }, // El usuario 1 tiene $1500
    { 2, 200.00m }   // El usuario 2 tiene $200
};

// Endpoint para consultar el saldo de un usuario
app.MapGet("/api/usuarios/{id}/saldo", (int id) =>
{
    if (usuarios.TryGetValue(id, out var saldo))
    {
        return Results.Ok(new { UsuarioId = id, Saldo = saldo });
    }
    return Results.NotFound(new { Mensaje = "Usuario no encontrado" });
});

// Nuevo Endpoint para debitar saldo
app.MapPost("/api/usuarios/{id}/debitar", (int id, MontoRequest request) =>
{
    if (!usuarios.TryGetValue(id, out var saldoActual))
        return Results.NotFound(new { Mensaje = "Usuario no encontrado" });

    if (saldoActual < request.Monto)
        return Results.BadRequest(new { Estado = "Rechazado", Motivo = "Saldo insuficiente" });

    // Debitamos el monto
    usuarios[id] = saldoActual - request.Monto;

    return Results.Ok(new 
    { 
        Estado = "Debitado",
        UsuarioId = id,
        Monto = request.Monto,
        SaldoRestante = usuarios[id]
    });
});

app.Run("http://localhost:5001");

public record MontoRequest(decimal Monto);