using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Infrastructure.Persistence.Configurations.TableConfigurations;

public class ShoeMeasurementConfiguration : IEntityTypeConfiguration<ShoeMeasurement>
{
    public void Configure(EntityTypeBuilder<ShoeMeasurement> builder)
    {
        builder.ToTable("ShoeMeasurements")
            .HasKey(p => p.Id);
        
        builder.Property(p => p.Value)
            .HasPrecision(3,1)
            .IsRequired();

        builder.HasOne(m => m.Shoe)
            .WithMany(s => s.ShoeMeasurements);
        
        builder.HasOne(m => m.MeasurementProperty)
            .WithMany(p => p.ShoeMeasurements);
        
        builder.HasOne(m => m.MeasurementMetric)
            .WithMany(m => m.ShoeMeasurements);
    }
}