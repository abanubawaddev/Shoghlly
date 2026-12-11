using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Support;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.Services.Interfaces;

public interface IReportService
{
    Task<ReportDto> CreateAsync(CreateReportDto dto, CancellationToken ct = default);

    // Admin and support only.
    Task<ReportDto> GetByIdAsync(int id, CancellationToken ct = default);
    Task<PagedResult<ReportDto>> GetAllAsync(CaseStatus? status, int page, int pageSize, CancellationToken ct = default);
    Task<ReportDto> HandleAsync(int id, HandleReportDto dto, CancellationToken ct = default);
}
