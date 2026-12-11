using Shoghlly.Application.DTOs.Compare;

namespace Shoghlly.Application.Services.Interfaces;

public interface ICompareService
{
    // Two or three providers, returned in the order they were requested.
    Task<IReadOnlyList<CompareProviderDto>> CompareAsync(IReadOnlyCollection<int> providerIds, CancellationToken ct = default);
}
