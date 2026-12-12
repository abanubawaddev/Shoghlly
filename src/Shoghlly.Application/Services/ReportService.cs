using System.Linq.Expressions;
using AutoMapper;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Support;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Support;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class ReportService(
    IRepository<Report> reports,
    IRepository<ServiceListing> listings,
    IRepository<User> users,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    INotificationService notifications,
    IMapper mapper) : IReportService
{
    public async Task<ReportDto> CreateAsync(CreateReportDto dto, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();

        if (dto.ListingId.HasValue == dto.ReportedUserId.HasValue)
            throw new DomainException("Report either a listing or a user, not both.");

        if (dto.ListingId is { } listingId)
        {
            if (!await listings.AnyAsync(l => l.Id == listingId, ct))
                throw new NotFoundException("Listing", listingId);
        }

        if (dto.ReportedUserId is { } reportedUserId)
        {
            if (reportedUserId == userId)
                throw new DomainException("You cannot report yourself.");

            if (!await users.AnyAsync(u => u.Id == reportedUserId, ct))
                throw new NotFoundException("User", reportedUserId);
        }

        var listingTarget = dto.ListingId;
        var userTarget = dto.ReportedUserId;
        var alreadyReported = await reports.AnyAsync(
            r => r.ReporterId == userId
                 && r.ListingId == listingTarget
                 && r.ReportedUserId == userTarget
                 && (r.Status == CaseStatus.Open || r.Status == CaseStatus.InReview),
            ct);
        if (alreadyReported)
            throw new DomainException("You already have an open report on this.");

        var report = new Report
        {
            ReporterId = userId,
            ListingId = dto.ListingId,
            ReportedUserId = dto.ReportedUserId,
            Reason = dto.Reason.Trim(),
            Status = CaseStatus.Open,
            CreatedBy = userId
        };

        await reports.AddAsync(report, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return mapper.Map<ReportDto>(report);
    }

    public async Task<ReportDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        EnsureStaff();

        var report = await reports.GetByIdAsync(id, ct) ?? throw new NotFoundException("Report", id);
        return mapper.Map<ReportDto>(report);
    }

    public async Task<PagedResult<ReportDto>> GetAllAsync(
        CaseStatus? status, int page, int pageSize, CancellationToken ct = default)
    {
        EnsureStaff();

        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        Expression<Func<Report, bool>>? predicate = null;
        if (status is { } wanted)
            predicate = r => r.Status == wanted;

        // IRepository has no paging, so this pages in memory. Fine while the report queue is small.
        var all = await reports.ListAsync(predicate, ct);
        var ordered = all.OrderByDescending(r => r.CreatedAt).ToList();
        var pageItems = ordered.Skip((page - 1) * pageSize).Take(pageSize).ToList();

        return new PagedResult<ReportDto>(mapper.Map<List<ReportDto>>(pageItems), ordered.Count, page, pageSize);
    }

    public async Task<ReportDto> HandleAsync(int id, HandleReportDto dto, CancellationToken ct = default)
    {
        EnsureStaff();

        var userId = currentUser.GetRequiredUserId();
        var report = await reports.GetByIdAsync(id, ct) ?? throw new NotFoundException("Report", id);

        report.Status = dto.Status;
        report.HandledById = userId;
        reports.Update(report);
        await unitOfWork.SaveChangesAsync(ct);

        if (dto.Status is CaseStatus.Resolved or CaseStatus.Rejected)
        {
            await notifications.SendAsync(
                report.ReporterId,
                "report.handled",
                "تمت مراجعة بلاغك",
                "Your report was reviewed",
                "راجع فريق الدعم بلاغك وأغلقه. شكرًا لمساعدتك في إبقاء المنصة آمنة.",
                "Our support team reviewed and closed your report. Thank you for helping keep the platform safe.",
                null,
                ct);
        }

        return mapper.Map<ReportDto>(report);
    }

    private void EnsureStaff()
    {
        if (!currentUser.IsInRole("Admin") && !currentUser.IsInRole("Support"))
            throw new ForbiddenException();
    }
}
