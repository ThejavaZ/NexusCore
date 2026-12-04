var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new { Status = "running" }));
app.MapGet("/health", () => Results.Ok(new { Status = "healthy" }));

app.Run();
