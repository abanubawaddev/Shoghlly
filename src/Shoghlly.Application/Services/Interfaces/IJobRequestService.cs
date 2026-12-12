using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.JobRequests;

namespace Shoghlly.Application.Services.Interfaces;

public interface IJobRequestService
{
    Task<JobRequestDto> CreateAsync(CreateJobRequestDto dto, CancellationToken ct);
    Task<JobRequestDto> GetAsync(int id, CancellationToken ct);
    Task<PagedResult<JobRequestDto>> GetMineAsync(int page, int pageSize, CancellationToken ct);
    Task<PagedResult<JobRequestDto>> GetAvailableAsync(int? categoryId, int page, int pageSize, CancellationToken ct);
    Task<JobRequestDto> AddImagesAsync(int id, IReadOnlyList<FileUpload> files, CancellationToken ct);
    Task CancelAsync(int id, CancellationToken ct);
}
