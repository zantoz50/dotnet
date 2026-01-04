using LearnDotNet.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LearnDotNet.Infrastructure.Persistence.Configurations
{
    public abstract class BaseConfiguration<TEntity> : IEntityTypeConfiguration<TEntity> where TEntity : BaseEntity
    {
        public virtual void Configure(EntityTypeBuilder<TEntity> builder)
        {

            builder.Property(p => p.Id)
                   .UseIdentityColumn(1, 1)
                   .ValueGeneratedOnAdd()
                   .IsRequired();
            builder.HasKey(p => p.Id);
            builder.Property(p => p.IsActive).IsRequired();
            builder.Property(p => p.CreatedBy).HasMaxLength(255).IsRequired(true);
            builder.Property(p => p.CreatedAt).IsRequired(true);
            builder.Property(p => p.LastUpdatedBy).HasMaxLength(255).IsRequired(false);
            builder.Property(p => p.LastUpdatedAt).IsRequired(false);
        }
    }
}
