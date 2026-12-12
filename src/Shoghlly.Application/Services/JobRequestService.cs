using AutoMapper;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.JobRequests;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class JobRequestService(IJobRequestRepository requests, IRepository<JobRequestImage> images,
    IMarketplaceDirectory directory, IFileStorageService storage, IUnitOfWork uow,
    ICurrentUserService user, IMapper mapper) : IJobRequestService
{
    private const int ExpiryDays = 14, MaxImages = 5;

    public async Task<JobRequestDto> CreateAsync(CreateJobRequestDto dto, CancellationToken ct)
    {
        var governorates = dto.GovernorateIds.Distinct().ToList();
        if (!await directory.SubCategoryExistsAsync(dto.CategoryId, ct)) throw new DomainException("Invalid sub category.");
        if (!await directory.CityExistsAsync(dto.CityId, ct)) throw new DomainException("Invalid city.");
        if (!await directory.GovernoratesActiveAsync(governorates, ct)) throw new DomainException("Invalid governorate.");

        var request = new JobRequest
        {
            CustomerId = user.GetRequiredUserId(),
            CategoryId = dto.CategoryId,
            CityId = dto.CityId,
            Title = dto.Title.Trim(),
            Description = dto.Description.Trim(),
            Budget = dto.Budget,
            PreferredDate = dto.PreferredDate,
            ExpiresAt = DateTime.UtcNow.AddDays(ExpiryDays),
            Governorates = governorates.Select(id => new JobRequestGovernorate { GovernorateId = id }).ToList()
        };
        await requests.AddAsync(request, ct);
        await uow.SaveChangesAsync(ct);
        return mapper.Map<JobRequestDto>(request);
    }

    public async Task<JobRequestDto> GetAsync(int id, CancellationToken ct)
    {
        var request = await FindAsync(id, ct);
        var userId = user.GetRequiredUserId();
        if (request.CustomerId != userId)
        {
            var providers = await directory.GetProvidersOwnedByAsync(userId, ct);
            var visible = providers.Any(p =>
                request.Offers.Any(o => o.ProviderId == p.Id) ||
                (request.IsOpen && request.Governorates.Any(g => p.GovernorateIds.Contains(g.GovernorateId))));
            if (!visible) throw new ForbiddenException();
        }
        return mapper.Map<JobRequestDto>(request);
    }

    public async Task<PagedResult<JobRequestDto>> GetMineAsync(int page, int pageSize, CancellationToken ct)
        => Map(await requests.GetByCustomerAsync(user.GetRequiredUserId(), Page(page), Size(pageSize), ct));

    public async Task<PagedResult<JobRequestDto>> GetAvailableAsync(int? categoryId, int page, int pageSize, CancellationToken ct)
    {
        var userId = user.GetRequiredUserId();
        var providers = await directory.GetProvidersOwnedByAsync(userId, ct);
        if (providers.Count == 0) throw new ForbiddenException("Activate a provider profile first.");
        var governorates = providers.SelectMany(p => p.GovernorateIds).Distinct().ToList();
        return Map(await requests.GetAvailableAsync(governorates, userId, categoryId, Page(page), Size(pageSize), ct));
    }

    public async Task<JobRequestDto> AddImagesAsync(int id, IReadOnlyList<FileUpload> files, CancellationToken ct)
    {
        var request = await FindOwnedOpenAsync(id, ct);
        if (files.Count == 0 || request.Images.Count + files.Count > MaxImages)
            throw new DomainException($"A request can have 1 to {MaxImages} images.");
        foreach (var file in files) file.EnsureImage();

        foreach (var file in files)
        {
            var url = await storage.SaveAsync(file.Content, file.FileName, "job-requests", ct);
            await images.AddAsync(new JobRequestImage { JobRequestId = id, ImageUrl = url }, ct);
        }
        await uow.SaveChangesAsync(ct);
        return mapper.Map<JobRequestDto>(await FindAsync(id, ct));
    }

    public async Task CancelAsync(int id, CancellationToken ct)
    {
        var request = await FindOwnedOpenAsync(id, ct);
        request.Status = JobRequestStatus.Cancelled;
        foreach (var offer in request.Offers.Where(o => o.Status == OfferStatus.Pending))
            offer.Status = OfferStatus.Rejected;
        await uow.SaveChangesAsync(ct);
    }

    private async Task<JobRequest> FindAsync(int id, CancellationToken ct)
        => await requests.GetWithDetailsAsync(id, ct) ?? throw new NotFoundException("JobRequest", id);

    private async Task<JobRequest> FindOwnedOpenAsync(int id, CancellationToken ct)
    {
        var request = await FindAsync(id, ct);
        if (request.CustomerId != user.GetRequiredUserId()) throw new ForbiddenException();
        if (!request.IsOpen) throw new DomainException("The job request is not open.");
        return request;
    }

    private PagedResult<JobRequestDto> Map(PagedResult<JobRequest> r)
        => new(mapper.Map<List<JobRequestDto>>(r.Items), r.TotalCount, r.Page, r.PageSize);

    private static int Page(int page) => Math.Max(page, 1);
    private static int Size(int size) => Math.Clamp(size, 1, 50);
}
