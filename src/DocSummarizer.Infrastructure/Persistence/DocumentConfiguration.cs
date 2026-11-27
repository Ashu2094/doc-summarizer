using DocSummarizer.Core.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocSummarizer.Infrastructure.Persistence.Configurations;

public sealed class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
	public void Configure(EntityTypeBuilder<Document> builder)
	{
		builder.HasKey(d => d.Id);

		builder.Property(d => d.Title).HasMaxLength(300).IsRequired();
		builder.Property(d => d.DocumentType).HasMaxLength(100).IsRequired();
		builder.Property(d => d.FileName).HasMaxLength(260).IsRequired();
		builder.Property(d => d.StoragePath).HasMaxLength(1000).IsRequired();
		builder.Property(d => d.ContentHash).HasMaxLength(64).IsRequired();
		builder.Property(d => d.UploadedBy).HasMaxLength(200).IsRequired();

		// The same file can't be uploaded twice.
		builder.HasIndex(d => d.ContentHash).IsUnique();

		// Store enums as readable text ("InReview") instead of numbers.
		builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20); 

		builder.HasMany(d => d.Pages)
			.WithOne()
			.HasForeignKey(p => p.DocumentId)
			.OnDelete(DeleteBehavior.Cascade);

		builder.HasMany(d => d.AiOutputs)
			.WithOne()
			.HasForeignKey(o => o.DocumentId)
			.OnDelete(DeleteBehavior.Cascade);
	}
}