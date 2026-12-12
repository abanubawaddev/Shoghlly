using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Search;

namespace Shoghlly.Application.Services.Interfaces;

public interface ISearchService
{
    Task<PagedResult<ListingSearchResultDto>> SearchAsync(ListingSearchDto filter, CancellationToken ct);
}