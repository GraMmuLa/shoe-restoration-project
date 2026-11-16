namespace ShoeRestorationProject.Features.ShoeImages.DTO;

public record ShoeImageRequest(string Name, byte[] ImageData, int ShoeId);