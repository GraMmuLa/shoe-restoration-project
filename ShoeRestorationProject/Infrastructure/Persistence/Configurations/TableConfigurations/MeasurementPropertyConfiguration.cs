using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Infrastructure.Persistence.Configurations.TableConfigurations;

public class MeasurementPropertyConfiguration : IEntityTypeConfiguration<MeasurementProperty>
{
    public void Configure(EntityTypeBuilder<MeasurementProperty> builder)
    {
        builder.ToTable("MeasurementProperties")
            .HasKey(p => p.Id);
        
        builder.Property(p => p.Name)
            .HasMaxLength(64)
            .IsRequired();
        
        builder.HasIndex(p => p.Name).IsUnique();
    }
}