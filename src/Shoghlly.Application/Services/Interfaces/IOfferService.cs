using Shoghlly.Application.DTOs.Offers;

namespace Shoghlly.Application.Services.Interfaces;

public interface IOfferService
{
    Task<OfferDto> CreateForRequestAsync(int jobRequestId, CreateOfferDto dto, CancellationToken ct);
    Task<OfferDto> CreateInChatAsync(int conversationId, CreateOfferDto dto, CancellationToken ct);
    Task<List<OfferDto>> GetForRequestAsync(int jobRequestId, CancellationToken ct);
    Task<List<OfferDto>> GetMineAsync(CancellationToken ct);
    Task<OfferDto> UpdateAsync(int id, UpdateOfferDto dto, CancellationToken ct);
    Task WithdrawAsync(int id, CancellationToken ct);
    Task RejectAsync(int id, CancellationToken ct);
    Task<int> AcceptAsync(int id, AcceptOfferDto dto, CancellationToken ct);
}