using DocSummarizer.Core.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocSummarizer.Infrastructure.Persistence.Configurations;

public sealed class AiOutputConfiguration : IEntityTypeConfiguration<AiOutput>
{
    public void Configure(EntityTypeBuilder<AiOutput> builder)
    {
        builder.HasKey(o => o.Id);

        builder.Property(o => o.Kind).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(o => o.ContentJson).IsRequired();
        builder.Property(o => o.Model).HasMaxLength(100).IsRequired();
        builder.Property(o => o.PromptVersion).HasMaxLength(50).IsRequired();
        builder.Property(o => o.ApprovedBy).HasMaxLength(200);

        // The dealer page asks: "approved summary for this document?" This index makes that fast.
        builder.HasIndex(o => new { o.DocumentId, o.Kind, o.Status });
    }
}