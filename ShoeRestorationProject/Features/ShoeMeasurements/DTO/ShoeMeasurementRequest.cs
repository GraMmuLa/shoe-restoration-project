namespace ShoeRestorationProject.Features.ShoeMeasurements.DTO;

public record ShoeMeasurementRequest(decimal Value, int ShoeId, int MeasurementPropertyId,
    int MeasurementMetricId);