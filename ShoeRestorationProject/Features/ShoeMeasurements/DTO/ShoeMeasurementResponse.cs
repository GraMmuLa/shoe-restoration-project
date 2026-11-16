using ShoeRestorationProject.Features.MeasurementMetrics.DTO;
using ShoeRestorationProject.Features.MeasurementProperties.DTO;
using ShoeRestorationProject.Features.Shoes.DTO;

namespace ShoeRestorationProject.Features.ShoeMeasurements.DTO;

public record ShoeMeasurementResponse(int Id, decimal Value, ShoeResponse Shoe,
    MeasurementPropertyResponse MeasurementProperty,
    MeasurementMetricResponse MeasurementMetric);