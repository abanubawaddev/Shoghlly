namespace Shoghlly.Application.DTOs.Providers;

public record UpdateProviderDto(
    string DisplayName,
    string? Bio,
    int CityId,
    double? Latitude,
    double? Longitude,
    string? CommercialRegNo,
    string? Address,
    bool IsAvailableNow,
    List<int>? AreaCityIds);