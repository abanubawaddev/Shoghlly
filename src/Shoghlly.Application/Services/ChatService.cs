using AutoMapper;
using Shoghlly.Application.Common;
using Shoghlly.Application.DTOs.Chat;
using Shoghlly.Application.Interfaces;
using Shoghlly.Application.Services.Interfaces;
using Shoghlly.Domain.Entities.Chat;
using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Exceptions;

namespace Shoghlly.Application.Services;

public class ChatService(IConversationRepository conversations, IRepository<Message> messages,
    IJobRequestRepository requests, IMarketplaceDirectory directory, IFileStorageService storage,
    IChatNotifier notifier, INotificationService notifications, IUnitOfWork uow,
    ICurrentUserService user, IMapper mapper) : IChatService
{
    public async Task<ConversationDto> StartAsync(StartConversationDto dto, CancellationToken ct)
    {
        var userId = user.GetRequiredUserId();
        var provider = await directory.GetProviderAsync(dto.ProviderId, ct)
                       ?? throw new NotFoundException("Provider", dto.ProviderId);
        var request = dto.JobRequestId is int requestId
            ? await requests.GetWithDetailsAsync(requestId, ct) ?? throw new NotFoundException("JobRequest", requestId)
            : null;

        int customerId;
        if (provider.OwnerUserId == userId)
        {
            // a provider can only open a chat about a job request he can see
            if (request is null || !request.IsOpen ||
                !request.Governorates.Any(g => provider.GovernorateIds.Contains(g.GovernorateId)))
                throw new ForbiddenException();
            customerId = request.CustomerId;
        }
        else
        {
            if (request is not null && request.CustomerId != userId) throw new ForbiddenException();
            customerId = userId;
        }
        if (customerId == provider.OwnerUserId) throw new DomainException("You cannot chat with yourself.");
        if (dto.ListingId is int listingId && !await directory.ListingBelongsToAsync(listingId, provider.Id, ct))
            throw new DomainException("Invalid listing.");

        var existing = await conversations.ListAsync(c => c.CustomerId == customerId && c.ProviderId == provider.Id
            && c.ListingId == dto.ListingId && c.JobRequestId == dto.JobRequestId, ct);
        if (existing.Count > 0) return mapper.Map<ConversationDto>(existing[0]);

        var conversation = new Conversation
        {
            CustomerId = customerId,
            ProviderId = provider.Id,
            ListingId = dto.ListingId,
            JobRequestId = dto.JobRequestId
        };
        await conversations.AddAsync(conversation, ct);
        await uow.SaveChangesAsync(ct);
        return mapper.Map<ConversationDto>(conversation);
    }

    public async Task<List<ConversationDto>> GetMineAsync(CancellationToken ct)
    {
        var userId = user.GetRequiredUserId();
        var providers = await directory.GetProvidersOwnedByAsync(userId, ct);
        return mapper.Map<List<ConversationDto>>(
            await conversations.GetForAsync(userId, providers.Select(p => p.Id).ToList(), ct));
    }

    public async Task<List<MessageDto>> GetMessagesAsync(int conversationId, int? beforeId, int take, CancellationToken ct)
    {
        await AuthorizeAsync(conversationId, ct);
        await conversations.MarkReadAsync(conversationId, user.GetRequiredUserId(), ct);
        return mapper.Map<List<MessageDto>>(
            await conversations.GetMessagesAsync(conversationId, beforeId, Math.Clamp(take, 1, 100), ct));
    }

    public async Task<MessageDto> SendAsync(int conversationId, SendMessageDto dto, FileUpload? file, CancellationToken ct)
    {
        var (conversation, ownerId) = await AuthorizeAsync(conversationId, ct);
        var userId = user.GetRequiredUserId();

        string? url = null;
        if (dto.Type is MessageType.Image or MessageType.Voice)
        {
            if (file is null) throw new DomainException("A file is required.");
            if (dto.Type == MessageType.Image) file.EnsureImage(); else file.EnsureAudio();
            url = await storage.SaveAsync(file.Content, file.FileName, "chat", ct);
        }

        var message = new Message
        {
            ConversationId = conversationId,
            SenderId = userId,
            Type = dto.Type,
            Body = dto.Body?.Trim(),
            MediaUrl = url,
            Latitude = dto.Latitude,
            Longitude = dto.Longitude
        };
        await messages.AddAsync(message, ct);
        await uow.SaveChangesAsync(ct);

        var result = mapper.Map<MessageDto>(message);
        await notifier.MessageSentAsync([conversation.CustomerId, ownerId], result, ct);
        var recipient = userId == conversation.CustomerId ? ownerId : conversation.CustomerId;
        await notifications.SendAsync(recipient, "NewMessage", "رسالة جديدة", "New message",
            "وصلتك رسالة جديدة", "You have a new message", $"/conversations/{conversationId}", ct);
        return result;
    }

    private async Task<(Conversation Conversation, int OwnerId)> AuthorizeAsync(int id, CancellationToken ct)
    {
        var conversation = await conversations.GetByIdAsync(id, ct) ?? throw new NotFoundException("Conversation", id);
        var provider = await directory.GetProviderAsync(conversation.ProviderId, ct)
                       ?? throw new NotFoundException("Provider", conversation.ProviderId);
        var userId = user.GetRequiredUserId();
        if (userId != conversation.CustomerId && userId != provider.OwnerUserId) throw new ForbiddenException();
        return (conversation, provider.OwnerUserId);
    }
}