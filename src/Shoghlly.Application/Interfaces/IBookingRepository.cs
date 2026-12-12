using Shoghlly.Application.Common;
using Shoghlly.Domain.Entities.Bookings;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.Interfaces;

public interface IBookingRepository : IRepository<Booking>
{
    // Tracked booking with Provider and Customer loaded. Use it when you are going to change the booking.
    Task<Booking?> GetDetailsAsync(int id, CancellationToken ct = default);

    // Bookings of one user, newest first. asProvider = false returns the bookings the user made as a customer.
    Task<PagedResult<Booking>> GetPagedForUserAsync(
        int userId, bool asProvider, BookingStatus? status, int page, int pageSize, CancellationToken ct = default);

    // Completed bookings per provider. Providers without any are missing from the result.
    Task<Dictionary<int, int>> GetCompletedCountsAsync(IReadOnlyCollection<int> providerIds, CancellationToken ct = default);
}
