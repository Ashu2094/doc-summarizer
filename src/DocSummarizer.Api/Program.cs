using System.Threading.RateLimiting;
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

// Every question costs tokens, so limit how fast one caller can ask: 10 questions per minute.
// (Per IP address for now; per signed-in user once sign-in exists.)
builder.Services.AddRateLimiter(limiter =>
{
    limiter.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
    limiter.AddPolicy("ask", http => RateLimitPartition.GetFixedWindowLimiter(
        http.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        _ => new FixedWindowRateLimiterOptions { PermitLimit = 10, Window = TimeSpan.FromMinutes(1) }));
});

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
}

app.UseHttpsRedirection();
app.UseRateLimiter();
app.MapControllers();

// Quick check that the Api can reach SQL Server: open https://localhost:<port>/health/db
app.MapGet("/health/db", async (AppDbContext db) =>
    await db.Database.CanConnectAsync()
        ? Results.Ok("Database connection OK")
        : Results.Problem("Cannot connect to the database"));

app.Run();