using AutoMapper;
using Shoghlly.Application.DTOs.Chat;
using Shoghlly.Application.DTOs.Offers;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Chat;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class OfferService(IOfferRepository offers, IJobRequestRepository requests,
    IConversationRepository conversations, IRepository<Message> messages, IMarketplaceDirectory directory,
    IBookingCreator bookings, INotificationService notifications, IChatNotifier notifier,
    IUnitOfWork uow, ICurrentUserService user, IMapper mapper) : IOfferService
{
    public async Task<OfferDto> CreateForRequestAsync(int jobRequestId, CreateOfferDto dto, CancellationToken ct)
    {
        var provider = await OwnedProviderAsync(dto.ProviderId, ct);
        var request = await requests.GetWithDetailsAsync(jobRequestId, ct)
                      ?? throw new NotFoundException("JobRequest", jobRequestId);
        if (!request.IsOpen) throw new DomainException("The job request is not open.");
        if (request.CustomerId == provider.OwnerUserId) throw new DomainException("You cannot offer on your own request.");
        if (!request.Governorates.Any(g => provider.GovernorateIds.Contains(g.GovernorateId)))
            throw new ForbiddenException("This request is outside your service area.");

        var offer = request.Offers.FirstOrDefault(o => o.ProviderId == provider.Id);
        if (offer is not null && offer.Status != OfferStatus.Withdrawn)
            throw new DomainException("You already sent an offer. Edit it instead.");
        if (offer is null)
        {
            offer = new Offer { ProviderId = provider.Id, JobRequestId = jobRequestId };
            await offers.AddAsync(offer, ct);
        }
        Apply(offer, dto.Price, dto.Description, dto.DurationDays, dto.ProposedDate);
        offer.Status = OfferStatus.Pending;
        await uow.SaveChangesAsync(ct);

        await notifications.SendAsync(request.CustomerId, "OfferReceived", "عرض سعر جديد", "New offer",
            $"وصلك عرض على طلب: {request.Title}", $"You received an offer on: {request.Title}",
            $"/job-requests/{request.Id}", ct);
        return mapper.Map<OfferDto>(offer);
    }

    public async Task<OfferDto> CreateInChatAsync(int conversationId, CreateOfferDto dto, CancellationToken ct)
    {
        var conversation = await conversations.GetByIdAsync(conversationId, ct)
                           ?? throw new NotFoundException("Conversation", conversationId);
        var provider = await OwnedProviderAsync(conversation.ProviderId, ct);
        if (conversation.CustomerId == provider.OwnerUserId) throw new DomainException("You cannot offer to yourself.");

        var offer = new Offer { ProviderId = provider.Id, ConversationId = conversationId };
        Apply(offer, dto.Price, dto.Description, dto.DurationDays, dto.ProposedDate);
        var message = new Message
        {
            ConversationId = conversationId,
            SenderId = provider.OwnerUserId,
            Type = MessageType.Offer,
            Offer = offer
        };
        await messages.AddAsync(message, ct);
        await uow.SaveChangesAsync(ct);

        await notifier.MessageSentAsync([conversation.CustomerId, provider.OwnerUserId], mapper.Map<MessageDto>(message), ct);
        await notifications.SendAsync(conversation.CustomerId, "OfferReceived", "عرض سعر جديد", "New offer",
            "وصلك عرض سعر في المحادثة", "You received an offer in chat", $"/conversations/{conversationId}", ct);
        return mapper.Map<OfferDto>(offer);
    }

    public async Task<List<OfferDto>> GetForRequestAsync(int jobRequestId, CancellationToken ct)
    {
        var request = await requests.GetByIdAsync(jobRequestId, ct)
                      ?? throw new NotFoundException("JobRequest", jobRequestId);
        if (request.CustomerId != user.GetRequiredUserId()) throw new ForbiddenException();
        return mapper.Map<List<OfferDto>>(await offers.GetForRequestAsync(jobRequestId, ct));
    }

    public async Task<List<OfferDto>> GetMineAsync(CancellationToken ct)
    {
        var providers = await directory.GetProvidersOwnedByAsync(user.GetRequiredUserId(), ct);
        return mapper.Map<List<OfferDto>>(await offers.GetForProvidersAsync(providers.Select(p => p.Id).ToList(), ct));
    }

    public async Task<OfferDto> UpdateAsync(int id, UpdateOfferDto dto, CancellationToken ct)
    {
        var offer = await PendingAsync(id, ct);
        await OwnedProviderAsync(offer.ProviderId, ct);
        Apply(offer, dto.Price, dto.Description, dto.DurationDays, dto.ProposedDate);
        await uow.SaveChangesAsync(ct);
        return mapper.Map<OfferDto>(offer);
    }

    public async Task WithdrawAsync(int id, CancellationToken ct)
    {
        var offer = await PendingAsync(id, ct);
        await OwnedProviderAsync(offer.ProviderId, ct);
        offer.Status = OfferStatus.Withdrawn;
        await uow.SaveChangesAsync(ct);
    }

    public async Task RejectAsync(int id, CancellationToken ct)
    {
        var offer = await PendingAsync(id, ct);
        EnsureCustomer(offer);
        offer.Status = OfferStatus.Rejected;
        await uow.SaveChangesAsync(ct);
        await NotifyProviderAsync(offer, "OfferRejected", "تم رفض عرضك", "Offer rejected", ct);
    }

    public async Task<int> AcceptAsync(int id, AcceptOfferDto dto, CancellationToken ct)
    {
        var offer = await PendingAsync(id, ct);
        var customerId = EnsureCustomer(offer);
        var provider = await directory.GetProviderAsync(offer.ProviderId, ct)
                       ?? throw new NotFoundException("Provider", offer.ProviderId);
        if (provider.OwnerUserId == customerId) throw new DomainException("You cannot book yourself.");
        if (!await directory.CityExistsAsync(dto.CityId, ct)) throw new DomainException("Invalid city.");
        if (offer.JobRequest is { IsOpen: false }) throw new DomainException("The job request is not open.");

        var bookingId = 0;
        await uow.ExecuteInTransactionAsync(async () =>
        {
            offer.Status = OfferStatus.Accepted;
            if (offer.JobRequestId is int requestId)
            {
                offer.JobRequest!.Status = JobRequestStatus.Closed;
                foreach (var other in await offers.GetForRequestAsync(requestId, ct))
                    if (other.Id != offer.Id && other.Status == OfferStatus.Pending)
                        other.Status = OfferStatus.Rejected;
            }
            await uow.SaveChangesAsync(ct);

            bookingId = await bookings.CreateFromOfferAsync(new AcceptedOffer(offer.Id, customerId, offer.ProviderId,
                offer.Price, dto.ScheduledAt, dto.CityId, dto.AddressText, dto.PayOnline), ct);
            await uow.SaveChangesAsync(ct);
        }, ct);

        await NotifyProviderAsync(offer, "OfferAccepted", "تم قبول عرضك", "Offer accepted", ct);
        return bookingId;
    }

    private async Task<ProviderInfo> OwnedProviderAsync(int providerId, CancellationToken ct)
    {
        var provider = await directory.GetProviderAsync(providerId, ct)
                       ?? throw new NotFoundException("Provider", providerId);
        if (provider.OwnerUserId != user.GetRequiredUserId()) throw new ForbiddenException();
        return provider;
    }

    private async Task<Offer> PendingAsync(int id, CancellationToken ct)
    {
        var offer = await offers.GetWithParentsAsync(id, ct) ?? throw new NotFoundException("Offer", id);
        if (offer.Status != OfferStatus.Pending) throw new DomainException("The offer is no longer pending.");
        return offer;
    }

    private int EnsureCustomer(Offer offer)
    {
        var customerId = offer.JobRequest?.CustomerId ?? offer.Conversation?.CustomerId;
        return customerId == user.GetRequiredUserId() ? customerId.Value : throw new ForbiddenException();
    }

    private async Task NotifyProviderAsync(Offer offer, string type, string ar, string en, CancellationToken ct)
    {
        var provider = await directory.GetProviderAsync(offer.ProviderId, ct);
        if (provider is not null)
            await notifications.SendAsync(provider.OwnerUserId, type, ar, en, ar, en, $"/offers/{offer.Id}", ct);
    }

    private static void Apply(Offer offer, decimal price, string description, int? days, DateTime? date)
    {
        offer.Price = price;
        offer.Description = description.Trim();
        offer.DurationDays = days;
        offer.ProposedDate = date;
    }
}
