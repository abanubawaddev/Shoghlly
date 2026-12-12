using Shoghlly.Domain.Enums;
using Shoghlly.Domain.Enums;

namespace Shoghlly.Application.DTOs.Listings;

public record CreateListingDto(
    int ProviderId,
    int CategoryId,        
    string Title,
    string Description,
    PricingType PricingType,
    decimal? Price,
    PriceUnit? Unit);