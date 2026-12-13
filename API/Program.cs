using BackEnd;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddSingleton<Datos>();

var app = builder.Build();
app.MapControllers();
app.Run();

public partial class Program { }