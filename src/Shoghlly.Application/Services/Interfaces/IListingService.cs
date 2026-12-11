using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Listings;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Listings;

namespace Shoghlly.Application.Services.Interfaces;

public interface IListingService
{
    Task<ListingDto> CreateAsync(CreateListingDto dto, CancellationToken ct = default);

    Task<ListingDto> GetByIdAsync(int id, CancellationToken ct = default);

    Task<PagedResult<ListingDto>> GetByProviderAsync(int providerId, int page, int pageSize, CancellationToken ct = default);

    Task<ListingDto> UpdateAsync(int id, UpdateListingDto dto, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);

    Task<ListingDto> AddImageAsync(int id, Stream content, string fileName, CancellationToken ct = default);
    Task RemoveImageAsync(int id, int imageId, CancellationToken ct = default);
}