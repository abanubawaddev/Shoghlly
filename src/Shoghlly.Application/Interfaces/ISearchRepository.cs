using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Search;

namespace Shoghlly.Application.Interfaces;

public interface ISearchRepository
{
    Task<PagedResult<ListingSearchResultDto>> SearchAsync(ListingSearchDto filter, int page, int pageSize,
        CancellationToken ct = default);
}