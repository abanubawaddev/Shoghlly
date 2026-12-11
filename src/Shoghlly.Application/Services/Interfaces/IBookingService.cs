using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Bookings;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.Services.Interfaces;

public interface IBookingService
{
    // Books an offer. This also accepts the offer, closes its job request and rejects the other offers.
    Task<BookingDto> CreateAsync(CreateBookingDto dto, CancellationToken ct = default);

    Task<BookingDto> GetByIdAsync(int id, CancellationToken ct = default);

    Task<PagedResult<BookingDto>> GetMyBookingsAsync(
        bool asProvider, BookingStatus? status, int page, int pageSize, CancellationToken ct = default);

    // Provider: Agreed -> InProgress
    Task<BookingDto> StartAsync(int id, CancellationToken ct = default);

    // Provider says the work is done. The customer still has to confirm.
    Task<BookingDto> MarkCompletedAsync(int id, CancellationToken ct = default);

    // Customer: InProgress -> Completed
    Task<BookingDto> ConfirmAsync(int id, CancellationToken ct = default);

    // Customer or provider: Agreed -> Cancelled
    Task<BookingDto> CancelAsync(int id, CancelBookingDto dto, CancellationToken ct = default);
}
