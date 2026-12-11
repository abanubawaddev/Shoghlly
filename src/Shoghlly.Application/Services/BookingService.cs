using AutoMapper;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Bookings;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Bookings;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Domain.Entities.Chat;
using Shoghlly.Domain.Entities.Providers;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class BookingService(
    IBookingRepository bookings,
    IRepository<Offer> offers,
    IRepository<JobRequest> jobRequests,
    IRepository<Conversation> conversations,
    IRepository<Provider> providers,
    IRepository<City> cities,
    IUnitOfWork unitOfWork,
    ICurrentUserService currentUser,
    INotificationService notifications,
    IMapper mapper) : IBookingService
{
    public async Task<BookingDto> CreateAsync(CreateBookingDto dto, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();

        var offer = await offers.GetByIdAsync(dto.OfferId, ct)
                    ?? throw new NotFoundException("Offer", dto.OfferId);

        // The customer is the owner of the job request, or the customer of the chat the offer was sent in.
        JobRequest? request = null;
        int customerId;
        if (offer.JobRequestId is { } requestId)
        {
            request = await jobRequests.GetByIdAsync(requestId, ct)
                      ?? throw new NotFoundException("Job request", requestId);
            customerId = request.CustomerId;
        }
        else if (offer.ConversationId is { } conversationId)
        {
            var conversation = await conversations.GetByIdAsync(conversationId, ct)
                               ?? throw new NotFoundException("Conversation", conversationId);
            customerId = conversation.CustomerId;
        }
        else
        {
            throw new DomainException("The offer is not linked to a job request or a conversation.");
        }

        if (customerId != userId)
            throw new ForbiddenException("Only the customer who received the offer can book it.");

        if (offer.Status != OfferStatus.Pending)
            throw new DomainException("This offer is no longer available.");

        if (request is not null && request.Status != JobRequestStatus.Open)
            throw new DomainException("This job request is no longer open.");

        var provider = await providers.GetByIdAsync(offer.ProviderId, ct)
                       ?? throw new NotFoundException("Provider", offer.ProviderId);

        if (provider.OwnerUserId == userId)
            throw new DomainException("You cannot book your own services.");

        var cityId = dto.CityId;
        if (!await cities.AnyAsync(c => c.Id == cityId, ct))
            throw new DomainException("The selected city does not exist.");

        var offerId = offer.Id;
        if (await bookings.AnyAsync(b => b.OfferId == offerId, ct))
            throw new DomainException("This offer already has a booking.");

        var booking = new Booking
        {
            OfferId = offer.Id,
            CustomerId = userId,
            ProviderId = offer.ProviderId,
            AgreedPrice = offer.Price,
            ScheduledAt = dto.ScheduledAt,
            CityId = dto.CityId,
            AddressText = dto.AddressText.Trim(),
            // Cash only for now, so there is no commission yet.
            PaymentMethod = PaymentMethod.Cash,
            CommissionRate = 0,
            CommissionAmount = 0,
            Status = BookingStatus.Agreed,
            CreatedBy = userId
        };
        booking.StatusHistory.Add(new BookingStatusHistory
        {
            OldStatus = null,
            NewStatus = BookingStatus.Agreed,
            ChangedById = userId,
            CreatedBy = userId
        });

        // Accepting the offer happens here, in the same save as the booking.
        offer.Status = OfferStatus.Accepted;
        offers.Update(offer);

        if (request is not null)
        {
            request.Status = JobRequestStatus.Closed;
            jobRequests.Update(request);

            var requestIdValue = request.Id;
            var otherOffers = await offers.ListAsync(
                o => o.JobRequestId == requestIdValue && o.Id != offerId && o.Status == OfferStatus.Pending, ct);
            foreach (var other in otherOffers)
            {
                other.Status = OfferStatus.Rejected;
                offers.Update(other);
            }
        }

        await bookings.AddAsync(booking, ct);
        await unitOfWork.SaveChangesAsync(ct);

        await notifications.SendAsync(
            provider.OwnerUserId,
            "booking.created",
            "حجز جديد",
            "New booking",
            "لديك حجز جديد على عرضك. راجع التفاصيل وابدأ التنفيذ في الموعد المحدد.",
            "You have a new booking on your offer. Review the details and start on the scheduled date.",
            $"/bookings/{booking.Id}",
            ct);

        return await GetByIdAsync(booking.Id, ct);
    }

    public async Task<BookingDto> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();
        var booking = await bookings.GetDetailsAsync(id, ct)
                      ?? throw new NotFoundException("Booking", id);

        if (!IsParticipant(booking, userId) && !IsStaff())
            throw new ForbiddenException();

        return mapper.Map<BookingDto>(booking);
    }

    public async Task<PagedResult<BookingDto>> GetMyBookingsAsync(
        bool asProvider, BookingStatus? status, int page, int pageSize, CancellationToken ct = default)
    {
        var userId = currentUser.GetRequiredUserId();
        page = Math.Max(1, page);
        pageSize = Math.Clamp(pageSize, 1, 50);

        var result = await bookings.GetPagedForUserAsync(userId, asProvider, status, page, pageSize, ct);
        var items = mapper.Map<List<BookingDto>>(result.Items);

        return new PagedResult<BookingDto>(items, result.TotalCount, result.Page, result.PageSize);
    }

    public async Task<BookingDto> StartAsync(int id, CancellationToken ct = default)
    {
        var (booking, userId) = await LoadForParticipantAsync(id, ct);
        if (booking.Provider.OwnerUserId != userId)
            throw new ForbiddenException("Only the provider can start the work.");

        var previous = booking.Status;
        booking.Start();
        RecordHistory(booking, previous, userId, null);
        await unitOfWork.SaveChangesAsync(ct);

        await notifications.SendAsync(
            booking.CustomerId,
            "booking.started",
            "بدأ تنفيذ الحجز",
            "Your booking has started",
            "بدأ مقدم الخدمة العمل على حجزك.",
            "The provider started working on your booking.",
            $"/bookings/{booking.Id}",
            ct);

        return mapper.Map<BookingDto>(booking);
    }

    public async Task<BookingDto> MarkCompletedAsync(int id, CancellationToken ct = default)
    {
        var (booking, userId) = await LoadForParticipantAsync(id, ct);
        if (booking.Provider.OwnerUserId != userId)
            throw new ForbiddenException("Only the provider can mark the work as completed.");

        // The status stays InProgress until the customer confirms, so no history row here.
        booking.MarkCompleted(DateTime.UtcNow);
        await unitOfWork.SaveChangesAsync(ct);

        await notifications.SendAsync(
            booking.CustomerId,
            "booking.completed",
            "أكّد إنهاء الحجز",
            "Please confirm the booking",
            "أنهى مقدم الخدمة العمل. أكّد الإنهاء ليتم إغلاق الحجز وتقييم الخدمة.",
            "The provider finished the work. Confirm it to close the booking and leave a review.",
            $"/bookings/{booking.Id}",
            ct);

        return mapper.Map<BookingDto>(booking);
    }

    public async Task<BookingDto> ConfirmAsync(int id, CancellationToken ct = default)
    {
        var (booking, userId) = await LoadForParticipantAsync(id, ct);
        if (booking.CustomerId != userId)
            throw new ForbiddenException("Only the customer can confirm the booking.");

        var previous = booking.Status;
        booking.Confirm(DateTime.UtcNow);
        RecordHistory(booking, previous, userId, null);
        await unitOfWork.SaveChangesAsync(ct);

        await notifications.SendAsync(
            booking.Provider.OwnerUserId,
            "booking.confirmed",
            "تم تأكيد الحجز",
            "Booking confirmed",
            "أكّد العميل إنهاء الحجز. يمكنك الآن تقييمه.",
            "The customer confirmed the booking. You can review it now.",
            $"/bookings/{booking.Id}",
            ct);

        return mapper.Map<BookingDto>(booking);
    }

    public async Task<BookingDto> CancelAsync(int id, CancelBookingDto dto, CancellationToken ct = default)
    {
        var (booking, userId) = await LoadForParticipantAsync(id, ct);

        var previous = booking.Status;
        booking.Cancel();
        RecordHistory(booking, previous, userId, dto.Reason.Trim());
        await unitOfWork.SaveChangesAsync(ct);

        var otherUserId = userId == booking.CustomerId ? booking.Provider.OwnerUserId : booking.CustomerId;
        await notifications.SendAsync(
            otherUserId,
            "booking.cancelled",
            "تم إلغاء الحجز",
            "Booking cancelled",
            "تم إلغاء الحجز من الطرف الآخر.",
            "The other side cancelled the booking.",
            $"/bookings/{booking.Id}",
            ct);

        return mapper.Map<BookingDto>(booking);
    }

    private async Task<(Booking Booking, int UserId)> LoadForParticipantAsync(int id, CancellationToken ct)
    {
        var userId = currentUser.GetRequiredUserId();
        var booking = await bookings.GetDetailsAsync(id, ct)
                      ?? throw new NotFoundException("Booking", id);

        if (!IsParticipant(booking, userId))
            throw new ForbiddenException();

        return (booking, userId);
    }

    private static bool IsParticipant(Booking booking, int userId)
        => booking.CustomerId == userId || booking.Provider.OwnerUserId == userId;

    private bool IsStaff() => currentUser.IsInRole("Admin") || currentUser.IsInRole("Support");

    private static void RecordHistory(Booking booking, BookingStatus previous, int userId, string? reason)
    {
        booking.StatusHistory.Add(new BookingStatusHistory
        {
            OldStatus = previous,
            NewStatus = booking.Status,
            ChangedById = userId,
            Reason = reason,
            CreatedBy = userId
        });
    }
}
