var builder = WebApplication.CreateBuilder(args);

var app = builder.Build();

app.MapGet("/", () => Results.Ok(new
{
    application = "Raju .NET AKS Sample",
    message = "Hello from ASP.NET Core running on Kubernetes!",
    status = "Running"
}));

app.MapGet("/health", () => Results.Ok(new
{
    status = "Healthy"
}));

app.MapGet("/api", () => Results.Ok(new
{
    service = "dotnet-backend",
    message = "This is a sample .NET API response",
    version = "1.0"
}));

app.Run();
