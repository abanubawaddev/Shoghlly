using AutoMapper;
using Shoghlly.Application.DTOs.Auth;
using Shoghlly.Application.DTOs.Providers;
using Shoghlly.Domain.Entities.Accounts;
using Shoghlly.Domain.Entities.Providers;

namespace Shoghlly.Application.Mappings;

public class AccountProfile : Profile
{
    public AccountProfile()
    {
        CreateMap<User, UserDto>()
            .ForMember(d => d.Roles,
                o => o.MapFrom(s => s.UserRoles.Select(ur => ur.Role.Name).ToList()));

        CreateMap<Provider, ProviderDto>()
            .ForMember(d => d.CityNameAr, o => o.MapFrom(s => s.City.NameAr))
            .ForMember(d => d.CityNameEn, o => o.MapFrom(s => s.City.NameEn))
            .ForMember(d => d.AreaCityIds,
                o => o.MapFrom(s => s.Areas.Select(a => a.CityId).OrderBy(id => id).ToList()))
            .ForMember(d => d.PortfolioItems,
                o => o.MapFrom(s => s.PortfolioItems.OrderByDescending(i => i.CreatedAt)));

        CreateMap<PortfolioItem, PortfolioItemDto>()
            .ForMember(d => d.Images, o => o.MapFrom(s => s.Images.OrderBy(i => i.Id)));

        CreateMap<PortfolioImage, PortfolioImageDto>()
            .ForMember(d => d.Url, o => o.MapFrom(s => s.ImageUrl));
    }
}