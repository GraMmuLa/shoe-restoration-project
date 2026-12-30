using System.Reflection;
using Microsoft.EntityFrameworkCore;
using ShoeRestorationProject.Domain.Models;

namespace ShoeRestorationProject.Infrastructure.Persistence;

public class AppDbContext : DbContext
{
    public AppDbContext()
    { }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    { }

    public virtual DbSet<Brand> Brands => Set<Brand>();

    public virtual DbSet<Color> Colors => Set<Color>();

    public virtual DbSet<Condition> Conditions => Set<Condition>();

    public virtual DbSet<Country> Countries => Set<Country>();

    public virtual DbSet<MeasurementMetric> MeasurementMetrics => Set<MeasurementMetric>();

    public virtual DbSet<MeasurementProperty> MeasurementProperties => Set<MeasurementProperty>();

    public virtual DbSet<Shoe> Shoes => Set<Shoe>();

    public virtual DbSet<ShoeImage> ShoeImages => Set<ShoeImage>();
    public virtual DbSet<ShoeMeasurement> ShoeMeasurements => Set<ShoeMeasurement>();

    public virtual DbSet<ShoeType> ShoeTypes => Set<ShoeType>();

    public virtual DbSet<Size> Sizes => Set<Size>();

    public virtual DbSet<SizeMetric> SizeMetrics => Set<SizeMetric>();

    public virtual DbSet<SkinType> SkinTypes => Set<SkinType>();
    public virtual DbSet<User> Users => Set<User>();

    public virtual DbSet<Role> Roles => Set<Role>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
    }
}
