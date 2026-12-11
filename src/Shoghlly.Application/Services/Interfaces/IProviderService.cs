using Shoghlly.Application.DTOs.Providers;

namespace Shoghlly.Application.Services.Interfaces;

public interface IProviderService
{
    Task<ProviderDto> CreateAsync(CreateProviderDto dto, CancellationToken ct = default);
    Task<ProviderDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<ProviderDto>> GetMineAsync(CancellationToken ct = default);
    Task<ProviderDto> UpdateAsync(int id, UpdateProviderDto dto, CancellationToken ct = default);
    Task<ProviderDto> SetAvailabilityAsync(int id, bool isAvailableNow, CancellationToken ct = default);
    Task<ProviderDto> SetLogoAsync(int id, Stream content, string fileName, CancellationToken ct = default);

    
    Task<IReadOnlyList<PortfolioItemDto>> GetPortfolioAsync(int providerId, CancellationToken ct = default);
    Task<PortfolioItemDto> AddPortfolioItemAsync(int providerId, CreatePortfolioItemDto dto, CancellationToken ct = default);
    Task<PortfolioItemDto> AddPortfolioImageAsync(int providerId, int itemId, Stream content, string fileName, CancellationToken ct = default);
    Task RemovePortfolioImageAsync(int providerId, int itemId, int imageId, CancellationToken ct = default);
    Task DeletePortfolioItemAsync(int providerId, int itemId, CancellationToken ct = default);
}