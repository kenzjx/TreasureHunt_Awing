var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();
builder.Services.AddDbContext<>();

builder.Services.AddCors("dev", opt =>
{
    
});
app.MapGet("/", () => "Hello World!");

app.Run();
