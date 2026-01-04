using LearnDotNet.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LearnDotNet.Infrastructure.Persistence.Configurations
{
    public class BookConfiguration : BaseConfiguration<Book>
    {
        public override void Configure(EntityTypeBuilder<Book> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Title).HasMaxLength(100).IsRequired(true);
            builder.Property(x => x.ISBN).HasMaxLength(50).IsRequired(true);
            builder.Property(x => x.Author).HasMaxLength(50).IsRequired(true);
        }
    }
}
