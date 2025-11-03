var builder = WebApplication.CreateBuilder(args);

// Adiciona serviços ao contêiner.
builder.Services.AddControllers();

var app = builder.Build();

// Configure o pipeline de solicitações HTTP.
app.UseAuthorization();
app.MapControllers();

app.Run();
