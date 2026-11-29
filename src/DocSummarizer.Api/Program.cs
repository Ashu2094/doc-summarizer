using DocSummarizer.Api.BackgroundJobs;
using DocSummarizer.Infrastructure;
using DocSummarizer.Infrastructure.Persistence;

var builder = WebApplication.CreateBuilder(args);

// Accept and return enums as text, so URLs and JSON can say "Summary" instead of 0.
builder.Services.AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter()));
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