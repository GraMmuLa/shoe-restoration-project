namespace ShoeRestorationProject.Domain.Models;

public class MeasurementProperty
{
    public int Id { get; set; }

    public string Name { get; set; } = null!;
    
    public ICollection<ShoeMeasurement> ShoeMeasurements = new List<ShoeMeasurement>();
}
