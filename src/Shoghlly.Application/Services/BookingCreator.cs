using Shoghlly.Application.Interfaces;
using Shoghlly.Domain.Entities.Bookings;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.Services;

public class BookingCreator(IBookingRepository bookings, IUnitOfWork unitOfWork) : IBookingCreator
{
    public async Task<int> CreateFromOfferAsync(AcceptedOffer offer, CancellationToken ct = default)
    {
        var booking = new Booking
        {
            OfferId = offer.OfferId,
            CustomerId = offer.CustomerId,
            ProviderId = offer.ProviderId,
            AgreedPrice = offer.Price,
            ScheduledAt = offer.ScheduledAt,
            CityId = offer.CityId,
            AddressText = offer.AddressText.Trim(),
            PaymentMethod = offer.PayOnline ? PaymentMethod.Online : PaymentMethod.Cash,
          
            CommissionRate = 0,
            CommissionAmount = 0,
            Status = BookingStatus.Agreed,
            CreatedBy = offer.CustomerId
        };

        booking.StatusHistory.Add(new BookingStatusHistory
        {
            OldStatus = null,
            NewStatus = BookingStatus.Agreed,
            ChangedById = offer.CustomerId,
            CreatedBy = offer.CustomerId
        });

        await bookings.AddAsync(booking, ct);

       
        await unitOfWork.SaveChangesAsync(ct);

        return booking.Id;
    }
}
    