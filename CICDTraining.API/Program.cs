using CICDTraining.API.Stores;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();

builder.Services.AddHealthChecks();

builder.Services.AddSingleton<ITaskStore, TaskStore>();

var app = builder.Build();

// Configure the HTTP request pipeline.

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();
app.MapHealthChecks("/health");
app.MapGet("/version", (IConfiguration configuration) =>
    Results.Ok(new { version = configuration["APP_VERSION"] ?? "local" }));

app.Run();

public partial class Program;
