using AutoMapper;
using Shoghlly.Application.DTOs.Reviews;
using Shoghlly.Domain.Entities.Reviews;

namespace Shoghlly.Application.Mappings;

public class ReviewProfile : Profile
{
    public ReviewProfile()
    {
        CreateMap<Review, ReviewDto>()
            .ForMember(d => d.Rating, o => o.MapFrom(s => (int)s.OverallRating))
            .ForMember(d => d.ReviewerName, o => o.MapFrom(s => s.Reviewer != null ? s.Reviewer.FullName : string.Empty));
    }
}
