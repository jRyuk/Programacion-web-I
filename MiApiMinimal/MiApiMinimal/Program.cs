var builder = WebApplication.CreateBuilder(args);

// Activar Swagger
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Middleware Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoints
app.MapGet("/", () => new
{
    Mensaje = "Servidor Activo",
    Estado = "OK",
    Hora = DateTime.Now
});

app.MapGet("/saludo/{nombre}", (string nombre) => new
{
    Mensaje = $"Hola, {nombre}!",
    Estado = "OK",
    Hora = DateTime.Now
});

app.Run();
