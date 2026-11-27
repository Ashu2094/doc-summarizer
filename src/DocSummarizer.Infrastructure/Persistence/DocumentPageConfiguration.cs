using DocSummarizer.Core.Documents;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace DocSummarizer.Infrastructure.Persistence.Configurations;

public sealed class DocumentPageConfiguration : IEntityTypeConfiguration<DocumentPage>
{
    public void Configure(EntityTypeBuilder<DocumentPage> builder)
    {
        // A page is identified by its document plus its page number.
        builder.HasKey(p => new { p.DocumentId, p.PageNumber });

        // nvarchar(max): a page can hold a lot of text.
        builder.Property(p => p.Text).IsRequired();
    }
}