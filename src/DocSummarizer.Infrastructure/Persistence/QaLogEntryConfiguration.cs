using DocSummarizer.Core.Documents;
using DocSummarizer.Core.QuestionAnswering;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocSummarizer.Infrastructure.Persistence.Configurations;

public sealed class QaLogEntryConfiguration : IEntityTypeConfiguration<QaLogEntry>
{
    public void Configure(EntityTypeBuilder<QaLogEntry> builder)
    {
        builder.ToTable("QaLog");
        builder.HasKey(q => q.Id);

        builder.Property(q => q.AskedBy).HasMaxLength(200).IsRequired();
        builder.Property(q => q.Question).HasMaxLength(1000).IsRequired();
        builder.Property(q => q.Answer).IsRequired();
        builder.Property(q => q.CitedPagesJson).HasMaxLength(500).IsRequired();
        builder.Property(q => q.Model).HasMaxLength(100).IsRequired();
        builder.Property(q => q.PromptVersion).HasMaxLength(50).IsRequired();

        // Deleting a document deletes its Q&A history.
        builder.HasOne<Document>()
            .WithMany()
            .HasForeignKey(q => q.DocumentId)
            .OnDelete(DeleteBehavior.Cascade);

        // For the insights page later: "not covered" questions per document, newest first.
        builder.HasIndex(q => new { q.DocumentId, q.Covered, q.CreatedAt });
    }
}
