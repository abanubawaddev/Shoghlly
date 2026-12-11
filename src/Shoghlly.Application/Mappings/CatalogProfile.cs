using AutoMapper;
using Shoghlly.Application.DTOs.Categories;
using Shoghlly.Application.DTOs.Locations;
using Shoghlly.Domain.Entities.Catalog;
using Shoghlly.Application.DTOs.Categories;
using Shoghlly.Application.DTOs.Listings;
using Shoghlly.Application.DTOs.Locations;
using Shoghlly.Domain.Entities.Catalog;

namespace Shoghlly.Application.Mappings;

public class CatalogProfile : Profile
{
    public CatalogProfile()
    {
        CreateMap<Governorate, GovernorateDto>();
        CreateMap<City, CityDto>();


        CreateMap<Category, CategoryDto>()
            .ForMember(d => d.Children, o => o.Ignore());

        CreateMap<ServiceListing, ListingDto>()
            .ForMember(d => d.ProviderDisplayName, o => o.MapFrom(s => s.Provider.DisplayName))
            .ForMember(d => d.ProviderIsVerified, o => o.MapFrom(s => s.Provider.IsVerified))
            .ForMember(d => d.ProviderAverageRating, o => o.MapFrom(s => s.Provider.AverageRating))
            .ForMember(d => d.CategoryNameAr, o => o.MapFrom(s => s.Category.NameAr))
            .ForMember(d => d.CategoryNameEn, o => o.MapFrom(s => s.Category.NameEn))
            .ForMember(d => d.Images, o => o.MapFrom(s => s.Images.OrderBy(i => i.SortOrder)));

        CreateMap<ListingImage, ListingImageDto>()
            .ForMember(d => d.Url, o => o.MapFrom(s => s.ImageUrl));
    }
}