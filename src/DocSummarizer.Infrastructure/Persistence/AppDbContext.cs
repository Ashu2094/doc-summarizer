using DocSummarizer.Core.Documents;
using Microsoft.EntityFrameworkCore;
using DocSummarizer.Core.QuestionAnswering;

namespace DocSummarizer.Infrastructure.Persistence;

/// <summary>
/// EF Core's gateway to SQL Server. Each DbSet becomes a table.
/// </summary>
public sealed class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Document> Documents => Set<Document>();
    public DbSet<DocumentPage> DocumentPages => Set<DocumentPage>();
    public DbSet<AiOutput> AiOutputs => Set<AiOutput>();
    public DbSet<QaLogEntry> QaLog => Set<QaLogEntry>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Picks up every IEntityTypeConfiguration class in this project (the Configurations folder).
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}