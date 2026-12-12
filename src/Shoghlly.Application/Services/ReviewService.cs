using AutoMapper;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Reviews;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Reviews;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class ReviewService(
    IReviewRepository reviews,
    IBookingRepository bookings,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    INotificationService notifications,
    IMapper mapper) : IReviewService
{
    public async Task<ReviewDto> CreateAsync(CreateReviewDto dto, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();
        var booking = await bookings.GetDetailsAsync(dto.BookingId, ct)
                      ?? throw new NotFoundException("Booking", dto.BookingId);

        ReviewDirection direction;
        int reviewedUserId;
        if (booking.CustomerId == userId)
        {
            direction = ReviewDirection.CustomerToProvider;
            reviewedUserId = booking.Provider.OwnerUserId;
        }
        else if (booking.Provider.OwnerUserId == userId)
        {
            direction = ReviewDirection.ProviderToCustomer;
            reviewedUserId = booking.CustomerId;
        }
        else
        {
            throw new ForbiddenException("Only the customer or the provider of this booking can review it.");
        }

        if (booking.Status != BookingStatus.Completed)
            throw new DomainException("You can only review a completed booking.");

        var bookingId = booking.Id;
        var side = direction;
        if (await reviews.AnyAsync(r => r.BookingId == bookingId && r.Direction == side, ct))
            throw new DomainException("You have already reviewed this booking.");

        var review = new Review
        {
            BookingId = booking.Id,
            ReviewerId = userId,
            Direction = direction,
            OverallRating = (byte)dto.Rating,
            Comment = string.IsNullOrWhiteSpace(dto.Comment) ? null : dto.Comment.Trim(),
            CreatedBy = userId
        };

        await reviews.AddAsync(review, ct);
        await unitOfWork.SaveChangesAsync(ct);

        await notifications.SendAsync(
            reviewedUserId,
            "review.received",
            "تقييم جديد",
            "New review",
            "تلقيت تقييمًا جديدًا على حجز مكتمل.",
            "You received a new review on a completed booking.",
            $"/bookings/{booking.Id}",
            ct);

        var saved = await reviews.GetDetailsAsync(review.Id, ct) ?? review;
        return mapper.Map<ReviewDto>(saved);
    }

    public async Task<PagedResult<ReviewDto>> GetForProviderAsync(
        int providerId, int page, int pageSize, CancellationToken ct = default)
    {
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var result = await reviews.GetForProviderAsync(providerId, page, pageSize, ct);
        var items = mapper.Map<List<ReviewDto>>(result.Items);

        return new PagedResult<ReviewDto>(items, result.TotalCount, result.Page, result.PageSize);
    }

    public async Task<IReadOnlyList<ReviewDto>> GetForBookingAsync(int bookingId, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();
        var booking = await bookings.GetDetailsAsync(bookingId, ct)
                      ?? throw new NotFoundException("Booking", bookingId);

        var isParticipant = booking.CustomerId == userId || booking.Provider.OwnerUserId == userId;
        var isStaff = currentUser.IsInRole("Admin") || currentUser.IsInRole("Support");
        if (!isParticipant && !isStaff)
            throw new ForbiddenException();

        var list = await reviews.GetForBookingAsync(bookingId, ct);
        return mapper.Map<List<ReviewDto>>(list);
    }
}
