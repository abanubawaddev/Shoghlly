using Shoghlly.Application.DTOs.Locations;
using Shoghlly.Application.DTOs.Locations;

namespace Shoghlly.Application.Services.Interfaces;

public interface ILocationService
{
    Task<IReadOnlyList<GovernorateDto>> GetGovernoratesAsync(bool activeOnly, CancellationToken ct = default);
    Task<IReadOnlyList<CityDto>> GetCitiesAsync(int governorateId, CancellationToken ct = default);

    
    Task<GovernorateDto> CreateGovernorateAsync(SaveGovernorateDto dto, CancellationToken ct = default);
    Task<GovernorateDto> UpdateGovernorateAsync(int id, SaveGovernorateDto dto, CancellationToken ct = default);
    Task<CityDto> CreateCityAsync(SaveCityDto dto, CancellationToken ct = default);
    Task<CityDto> UpdateCityAsync(int id, SaveCityDto dto, CancellationToken ct = default);
}