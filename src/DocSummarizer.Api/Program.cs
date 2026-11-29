using DocSummarizer.Api.BackgroundJobs;
using DocSummarizer.Infrastructure;
using DocSummarizer.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddHostedService<DocumentProcessingWorker>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.MapControllers();

// Quick check that the Api can reach SQL Server: open https://localhost:<port>/health/db
app.MapGet("/health/db", async (AppDbContext db) =>
    await db.Database.CanConnectAsync()
        ? Results.Ok("Database connection OK")
        : Results.Problem("Cannot connect to the database"));

app.Run();