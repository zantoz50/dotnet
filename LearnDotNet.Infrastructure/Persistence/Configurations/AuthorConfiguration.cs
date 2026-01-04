using LearnDotNet.Domain.Entities;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LearnDotNet.Infrastructure.Persistence.Configurations
{
    public class AuthorConfiguration : BaseConfiguration<Author>
    {
        public override void Configure(EntityTypeBuilder<Author> builder)
        {
            base.Configure(builder);

            builder.Property(x => x.Name).HasMaxLength(100).IsRequired(true);
        }
    }
}
