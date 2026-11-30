using FunctionalFoundations.Api.Features.Health;

var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapHealthEndpoint();

app.Run();
