using AutoMapper;
using Shoghlly.Application.DTOs.JobRequests;
using Shoghlly.Application.DTOs.Offers;
using Shoghlly.Domain.Entities.Requests;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.Mappings;

public class RequestProfile : Profile
{
    public RequestProfile()
    {
        CreateMap<JobRequest, JobRequestDto>()
            .ForMember(d => d.Status, o => o.MapFrom(s =>
                s.Status == JobRequestStatus.Open && s.ExpiresAt <= DateTime.UtcNow ? JobRequestStatus.Expired : s.Status))
            .ForMember(d => d.GovernorateIds, o => o.MapFrom(s => s.Governorates.Select(g => g.GovernorateId)))
            .ForMember(d => d.ImageUrls, o => o.MapFrom(s => s.Images.Select(i => i.ImageUrl)));
        CreateMap<Offer, OfferDto>();
    }
}
