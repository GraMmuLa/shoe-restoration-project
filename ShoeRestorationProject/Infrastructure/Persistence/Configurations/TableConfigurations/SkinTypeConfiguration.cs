using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Infrastructure.Persistence.Configurations.TableConfigurations;

public class SkinTypeConfiguration : IEntityTypeConfiguration<SkinType>
{
    public void Configure(EntityTypeBuilder<SkinType> builder)
    {
        builder.ToTable("SkinTypes")
            .HasKey(p => p.Id);
        
        builder.Property(p => p.Name)
            .HasMaxLength(64)
            .IsRequired();
        
        builder.HasIndex(p => p.Name).IsUnique();
    }
}