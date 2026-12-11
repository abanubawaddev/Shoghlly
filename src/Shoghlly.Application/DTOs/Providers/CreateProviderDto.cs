using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Providers;

public record CreateProviderDto(
    ProviderType Type,
    string DisplayName,
    string? Bio,
    int CityId,
    double? Latitude,
    double? Longitude,
    string? CommercialRegNo,   
    string? Address,           
    List<int>? AreaCityIds);