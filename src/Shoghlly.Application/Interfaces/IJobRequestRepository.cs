using Shoghlly.Application.Common;
using Shoghlly.Domain.Entities.Requests;

namespace Shoghlly.Application.Interfaces;

public interface IJobRequestRepository : IRepository<JobRequest>
{
    Task<JobRequest?> GetWithDetailsAsync(int id, CancellationToken ct = default);
    Task<PagedResult<JobRequest>> GetByCustomerAsync(int customerId, int page, int pageSize, CancellationToken ct = default);
    Task<PagedResult<JobRequest>> GetAvailableAsync(IReadOnlyCollection<int> governorateIds, int userId,
        int? categoryId, int page, int pageSize, CancellationToken ct = default);
}
