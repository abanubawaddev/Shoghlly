using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Reviews;

namespace Shoghlly.Application.Services.Interfaces;

public interface IReviewService
{
    Task<ReviewDto> CreateAsync(CreateReviewDto dto, CancellationToken ct = default);

    Task<PagedResult<ReviewDto>> GetForProviderAsync(int providerId, int page, int pageSize, CancellationToken ct = default);

    Task<IReadOnlyList<ReviewDto>> GetForBookingAsync(int bookingId, CancellationToken ct = default);
}
