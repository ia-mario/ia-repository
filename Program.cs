var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/version", () => Results.Ok(new
{
    version = typeof(Program).Assembly.GetName().Version!.ToString()
}));

app.Run();
