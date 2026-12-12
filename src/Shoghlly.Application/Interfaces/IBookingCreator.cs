namespace Shoghlly.Application.Interfaces;

public record AcceptedOffer(int OfferId, int CustomerId, int ProviderId, decimal Price,
    DateTime ScheduledAt, int CityId, string AddressText, bool PayOnline);

public interface IBookingCreator
{
    Task<int> CreateFromOfferAsync(AcceptedOffer offer, CancellationToken ct = default);
}